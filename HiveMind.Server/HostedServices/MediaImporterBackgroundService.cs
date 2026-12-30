using FFMpegCore;
using HiveMind.Server.Domain.Importer;
using HiveMind.Server.Services;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace HiveMind.Server.HostedServices;

public partial class MediaImporterBackgroundService(
    IServiceScopeFactory scopeFactory, 
    ILogger<MediaImporterBackgroundService> logger,
    ImportStatusService importStatusService) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<MediaImporterBackgroundService> _logger = logger;
    private readonly string fileFormats = "mp4|avi|mkv|mov|wmv|flv|webm|m4v";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await importStatusService.UpdateStatusAsync(
            new BackgroundServiceStatusDto(
                State.Running,
                "Looking for Items"
            )
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var libraryService = scope.ServiceProvider.GetRequiredService<ILibraryService>();
                var mediaItemService = scope.ServiceProvider.GetRequiredService<IMediaItemService>();
                var settingsService = scope.ServiceProvider.GetRequiredService<ISettingService>();
                
                var unprocessedLibraries = libraryService.GetUnprocessedLibraries();

                _logger.LogInformation("MediaImporterBackgroundService is running at: {time}", DateTimeOffset.Now);
                _logger.LogInformation("Found {Count} Unprocessed Libraries", unprocessedLibraries.Count());

                var targetLibary = unprocessedLibraries.FirstOrDefault();

                var mediaItems = new List<VideoMeta>();
                var mediaItemsToDelete = new List<Entities.MediaItem>();

                var settings = settingsService.Get().ToDictionary(x => x.Name, y => y.Value);

                var mountedPath = settings["Import_Location"] ?? string.Empty;

                if (targetLibary != null && !targetLibary.IsProcessed)
                {
                    var currentMediaItems = mediaItemService.GetMediaItemLibraryID(targetLibary.Id);

                    if (targetLibary.Path != null && targetLibary.Path != string.Empty)
                    {
                        _logger.LogInformation("Processing Library: {LibraryName}", targetLibary.Name);

                        var files = new List<string>();

                        try
                        {
                            var pathsToIgnore = targetLibary.PathsToIgnore == string.Empty ? [] : targetLibary.PathsToIgnore.Split(';');
                            var properPath = Path.Join(mountedPath.TrimEnd('/'), targetLibary.Path.TrimStart('/'));

                            files.AddRange(
                                Directory.GetFiles(properPath, "*.*", SearchOption.AllDirectories)
                                .Where(x => Regex.IsMatch(x, $".*[.]({fileFormats})$"))
                                .Where(x => pathsToIgnore.Length == 0 || !pathsToIgnore.Any(path => x.Contains(path)))
                                );
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e, "Error while getting files from library path: {LibraryPath}", targetLibary.Path);
                            // Mark the library as processed even if there was an error
                            targetLibary.IsProcessed = true;
                            libraryService.Update(targetLibary);
                            continue;
                        }

                        mediaItemsToDelete = [..currentMediaItems.ExceptBy(files, x => Path.Join(mountedPath.TrimEnd('/'), x.FilePath.TrimStart('/')))];
                        
                        // remove files that are already in currentMediaItems
                        files = files.Where((x) => currentMediaItems.Any(y => Path.Join(mountedPath.TrimEnd('/'), y.FilePath.TrimStart('/')) == x) == false).ToList();

                        await importStatusService.UpdateStatusAsync(
                            new BackgroundServiceStatusDto(
                                State.Processing,
                                $"Library Id: {targetLibary.Id}, found {files.Count} files..."
                            )
                        );

                        var importer = ImporterFactory.Resolve(targetLibary.Type);

                        var tagService = scope.ServiceProvider.GetRequiredService<ITagService>();
                        var showService = scope.ServiceProvider.GetRequiredService<IShowService>();
                        var queryService = scope.ServiceProvider.GetRequiredService<IQueryService>();

                        var importerResults = importer.Generate(files, mountedPath, targetLibary.Path, targetLibary.DefaultTags, showService, tagService, queryService);

                        await importStatusService.UpdateStatusAsync(
                            new BackgroundServiceStatusDto(
                                State.Processing,
                                $"Library Id: {targetLibary.Id} Using FFMpeg to get Media Info"
                            )
                        );

                        var filesProcessed = 0;
                        foreach (var importerResult in importerResults)
                        {
                            var mediaInfo = await FFProbe.AnalyseAsync(importerResult.FullPath);

                            if (mediaInfo.PrimaryVideoStream != null)
                            {
                                importerResult.Duration = mediaInfo.Duration.TotalMilliseconds;
                                importerResult.Height = mediaInfo.VideoStreams[0].Height;
                                importerResult.Width = mediaInfo.VideoStreams[0].Width;
                                importerResult.Resolution = mediaInfo.VideoStreams[0].DisplayAspectRatio.ToString();
                            }
                            else
                            {
                                _logger.LogInformation("Skipping file: {FilePath}: No video stream", importerResult.Path);
                            }

                            var needsCropping = await DetectCropAsync(importerResult.FullPath, stoppingToken);
                            
                            if(needsCropping != null && needsCropping.X > 40) importerResult.HasBlackBars = true;

                            mediaItems.Add(importerResult);
                            
                            await importStatusService.UpdateStatusAsync(
                                new BackgroundServiceStatusDto(
                                    State.Processing,
                                    $"Library Id: {targetLibary.Id}, FFMpeg finished processing {++filesProcessed} of {files.Count} files..."
                                )
                            );
                        }
                    }

                    mediaItemService.Create(mediaItems.Select(x => ConvertMetaToMediaItem(x, targetLibary.Id)));    

                    if(mediaItemsToDelete.Count != 0)
                    {
                        mediaItemService.Delete(mediaItemsToDelete);
                    }

                    libraryService.MarkLibraryAsProcessed(targetLibary);
                    _logger.LogInformation("Finished processing Library: {LibraryName}", targetLibary.Name);

                    await importStatusService.UpdateStatusAsync(
                        new BackgroundServiceStatusDto(
                            State.Completed,
                            $"Library Id: {targetLibary.Id} Finished Processing Import"
                        )
                    );
                }
            
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker is shutting down gracefully.");
                break; 
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred during media import batch processing");
                await SafeDelayAsync(TimeSpan.FromSeconds(30), stoppingToken);
            }

            await SafeDelayAsync(TimeSpan.FromMinutes(1), stoppingToken); // Example delay
        }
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

    private static Entities.MediaItem ConvertMetaToMediaItem(VideoMeta meta, int libraryId)
    {
        return new Entities.MediaItem
        {
            Title = meta.Name,
            Duration = (int)meta.Duration,
            Width = meta.Width,
            Height = meta.Height,
            Resolution = meta.Resolution,
            ShowId = meta.ShowId,
            EpisodeNumber = meta.EpisodeNumber,
            SeasonNumber = meta.SeasonNumber,
            FilePath = meta.Path,
            LibraryId = libraryId,
            Tags = meta.Tags,
            HasBlackBars = meta.HasBlackBars
        };
    }

    public sealed record CropSettings(
    int Width,
    int Height,
    int X,
    int Y);

    public async Task<CropSettings?> DetectCropAsync(
    string filePath,
    CancellationToken cancellationToken = default)
    {
        var info = await FFProbe.AnalyseAsync(filePath);

        var video = info.VideoStreams.FirstOrDefault();

        if (video == null)
            return null;

        var duration = video.Duration;

        var sampleDuration = TimeSpan.FromSeconds(
            Math.Min(20, duration.TotalSeconds));

        var start = TimeSpan.FromSeconds(
            Math.Max(
                0,
                duration.TotalSeconds / 2 -
                sampleDuration.TotalSeconds / 2));

        var psi = new ProcessStartInfo
        {
            FileName = GlobalFFOptions.GetFFMpegBinaryPath(),
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };

        psi.ArgumentList.Add("-ss");
        psi.ArgumentList.Add(
            start.TotalSeconds.ToString(
                System.Globalization.CultureInfo.InvariantCulture));

        psi.ArgumentList.Add("-i");
        psi.ArgumentList.Add(filePath);

        psi.ArgumentList.Add("-t");
        psi.ArgumentList.Add(
            sampleDuration.TotalSeconds.ToString(
                System.Globalization.CultureInfo.InvariantCulture));

        psi.ArgumentList.Add("-vf");
        psi.ArgumentList.Add(
            "cropdetect=limit=40:round=2:reset=300," +
            "metadata=mode=print");

        psi.ArgumentList.Add("-f");
        psi.ArgumentList.Add("null");

        psi.ArgumentList.Add("-");

        using var process = new Process
        {
            StartInfo = psi
        };

        process.Start();

        var stderr = await process.StandardError.ReadToEndAsync(
            cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        return ParseCrop(stderr);
    }

    private static CropSettings? ParseCrop(string output)
    {
        var matches = CropRegex().Matches(output);

        if (matches.Count == 0)
            return null;

        // Last detection is the final crop recommendation.
        var match = matches[^1];

        return new CropSettings(
            int.Parse(match.Groups[1].Value),
            int.Parse(match.Groups[2].Value),
            int.Parse(match.Groups[3].Value),
            int.Parse(match.Groups[4].Value));
    }

    [GeneratedRegex(@"crop=(\d+):(\d+):(\d+):(\d+)")]
    private static partial Regex CropRegex();
}
