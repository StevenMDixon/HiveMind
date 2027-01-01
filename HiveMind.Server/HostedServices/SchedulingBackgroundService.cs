using HiveMind.Server.Domain.Enums;
using HiveMind.Server.HostedServices;
using HiveMind.Server.Domain.Scheduler;
using HiveMind.Server.Domain.Scheduler.Batches;
using HiveMind.Server.Domain.Scheduler.DataProvider;
using HiveMind.Server.Entities;
using HiveMind.Server.Services;
using HiveMind.Server.Domain.DroneManager;

namespace HiveMind.Server.HostedServices;

public class SchedulingBackgroundService(
    IServiceScopeFactory scopeFactory, 
    ILogger<SchedulingBackgroundService> logger,
    SchedulerStatusService schedulerStatusService,
    DroneManagerService droneManagerService
    ) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<SchedulingBackgroundService> _logger = logger;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await schedulerStatusService.UpdateStatusAsync(
            new BackgroundServiceStatusDto(
                State.Running,
                "Looking for Items"
            )
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateAsyncScope();
                var libraryService = scope.ServiceProvider.GetRequiredService<ILibraryService>();
                var unprocessedLibraries = libraryService.GetUnprocessedLibraries();

                if (unprocessedLibraries != null && unprocessedLibraries.Any())
                {
                    _logger.LogInformation("Skipping processing due to unprocessed libraries.");
                    await SafeDelayAsync(TimeSpan.FromSeconds(30), stoppingToken);
                    continue;
                }

                await CleanupSchedules(scope, stoppingToken);

                await ProcessBatch(scope, stoppingToken);

                await CreateBatches(scope, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker is shutting down gracefully.");
                break; 
            }
            catch (Exception e)
            {
                await schedulerStatusService.UpdateStatusAsync(
                    new BackgroundServiceStatusDto(
                        State.Failed,
                        $"Error occurred during scheduling background service processing"
                    )
                );
                _logger.LogError(e, "Error occurred during scheduling background service processing");
                await SafeDelayAsync(TimeSpan.FromSeconds(30), stoppingToken);
                continue;
            }

            await SafeDelayAsync(TimeSpan.FromMinutes(1), stoppingToken); // Example delay
        }
    }

    private async Task CleanupSchedules(IServiceScope scope, CancellationToken stoppingToken)
    {
        var settingsService = scope.ServiceProvider.GetRequiredService<ISettingService>();
        var batchService = scope.ServiceProvider.GetRequiredService<IBatchService>();
        var scheduleService = scope.ServiceProvider.GetRequiredService<ISchedulingService>();

        var retentionDaysSetting = settingsService.GetByName("Schedule Retention Days");
        if (retentionDaysSetting != null && int.TryParse(retentionDaysSetting.Value, out int retentionDays))
        {
            var cutoffDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-retentionDays));

            var oldSchedulingResults = scheduleService.GetSchedulingResults(cutoffDate);

            foreach (var result in oldSchedulingResults)
            {
                if (File.Exists(result.Path))
                {
                    File.Delete(result.Path);
                }

                scheduleService.Delete(result);
            }

            var oldBatchResults = batchService.GetBatchesBeforeDate(cutoffDate);

            var batchesToDelete = new List<ScheduleBatch>();

            foreach (var batch in oldBatchResults)
            {
                var batchChildren = batch?.ScheduleBatchItems?.All(item => item.ScheduleDate <= cutoffDate) ?? true;

                if (batch != null && batchChildren)
                {
                    batchesToDelete.Add(batch);
                }
            }

            batchService.Delete(batchesToDelete);
        }
    }

    private async Task CreateBatches(IServiceScope scope, CancellationToken stoppingToken)
    {
        var programStrategyService = scope.ServiceProvider.GetRequiredService<IProgramStrategyService>();
        var batchService = scope.ServiceProvider.GetRequiredService<IBatchService>();

        var programToProcess = programStrategyService.GetAvailableStrategiesToProcess();

        if (!programToProcess.Any())
        {
            //_logger.LogInformation("No Programs to Process");
            return;
        }
        foreach (var program in programToProcess)
        {
            var startDate = DateOnly.FromDateTime(DateTime.Now);
            var endDate = DateOnly.FromDateTime(DateTime.Now.AddDays(program.AdvancedDays));

            if (program.LastScheduleDate != null && program.LastScheduleDate == startDate)
            {   
                startDate = program.LastScheduleDate.Value.AddDays(1);
            }

            var batch = BatchGenerator.Generate(program, startDate, endDate);

            batchService.Create(batch);

            program.LastScheduleDate = endDate;

            programStrategyService.Update(program);
        }
    }

    private async Task ProcessBatch(IServiceScope scope, CancellationToken stoppingToken)
    {
        var batchService = scope.ServiceProvider.GetRequiredService<IBatchService>();

        var openBatches = batchService.GetUnprocessedBatches();

        var batch = openBatches.FirstOrDefault();

        if (batch == null)
        {
            _logger.LogInformation("No open batches found.");
            return;
        }
        // each batch item represents a day in the overall schedule.
        var batchItemsToProcess = batch.ScheduleBatchItems?.Where(x => x.IsCompleted == false);

        var lineupService = scope.ServiceProvider.GetRequiredService<ILineupService>();

        // Complete batch early if there are no items to process
        if (batchItemsToProcess == null || !batchItemsToProcess.Any())
        {
           
            batch.Status = BatchStatus.Completed;
            batchService.Update(batch);
            _logger.LogWarning("Batch {BatchId} has no items to process.", batch.Id);

            await schedulerStatusService.UpdateStatusAsync(
                new BackgroundServiceStatusDto(
                    State.Completed,
                    $"Batch: {batch.Id} is completed"
                )
            );

            return;
        }

        var programScheduleLineupService  = scope.ServiceProvider.GetRequiredService<IProgramStrategyLineupService>();

        // Process each batch item
        foreach (var batchItem in batchItemsToProcess)
        {
            await schedulerStatusService.UpdateStatusAsync(
                new BackgroundServiceStatusDto(
                    State.Running,
                    $"Processing batch item for batch: {batch.Id}"
                )
            );

            if(stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Cancellation requested. Stopping batch processing for batch {BatchId}.", batch.Id);
                return;
            }

            var lineup = programScheduleLineupService.GetProgramStrategyLineupById(batchItem.ProgramStrategyLineupId ?? 0);


            var schedulerDataProvider = scope.ServiceProvider
                .GetRequiredService<ScheduleDataProvider>();

            var scheduler = new Scheduler(scope.ServiceProvider, schedulerDataProvider);

            await scheduler.GenerateSchedule(lineup?.LineupId ?? 0, batch.ProgramStrategyId ?? 0, batchItem.ScheduleDate);

            // Mark the batch item as completed
            batchItem.IsCompleted = true;
            batchService.UpdateBatchItem(batchItem);
            
            await droneManagerService.ScheduleUpdatedAsync(new DroneManagerServiceStatusDto(
                $"Schedule updated for batch item {batchItem.Id}"
            ));
        }

        return;
    }

    private static async Task SafeDelayAsync(TimeSpan delay, CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(delay, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Ignore cancellation during delay so the loop exits cleanly
        }
    }
}
