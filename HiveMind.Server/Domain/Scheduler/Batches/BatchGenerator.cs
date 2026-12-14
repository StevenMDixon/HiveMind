using HiveMind.Server.Domain.Scheduler;
using HiveMind.Server.Entities;

namespace HiveMind.Server.Domain.Scheduler.Batches;

public static class BatchGenerator
{
    public static ScheduleBatch Generate(ProgramStrategy programStrategy, DateOnly start, DateOnly end)
    {
        var batchItems = new List<ScheduleBatchItem>();
        for (var date = start; date <= end; date = date.AddDays(1))
            {
                batchItems.Add(new ScheduleBatchItem
                {
                    ScheduleDate = date,
                    IsCompleted = false,
                    OutputFilePath = programStrategy.Id.ToString(),
                    ProgramStrategyLineupId = LineUpSelectionMapper.GetMatchingProgramStrategyLineup(programStrategy, date)
                });
            }

        var batch = new ScheduleBatch
        {
            ProgramStrategyId = programStrategy.Id,
            ScheduleBatchItems = batchItems,
            StartDate = start,
            EndDate = end
        };

        return batch;
    }
}