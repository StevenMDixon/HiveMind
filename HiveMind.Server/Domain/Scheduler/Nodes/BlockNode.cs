using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler.Sources;

namespace HiveMind.Server.Domain.Scheduler.Nodes;

public enum ShuffleOptions
{
    Shuffle,
    ShuffleBeforeRepeat,
    ShuffleDuringRepeat
}

public class PlayoutOptions
{
    public int RepeatCount { get; set; } = 0;
    public bool Shuffle { get; set; } = false;
    public ShuffleOptions? ShuffleOption { get; set; } = ShuffleOptions.Shuffle;
}

public class BlockNode: INode
{
    public string Name { get; set; } = string.Empty;
    public string? Logo { get; set; } = string.Empty;
    public Dictionary<TransitionSlot, IDataSource> Sources { get; set; } = new Dictionary<TransitionSlot, IDataSource>();
    public Dictionary<TransitionType, int> Transitions { get; set; } = new Dictionary<TransitionType, int>();
    public List<INode> Segments { get; set; } = new List<INode>();
    public PlayoutOptions? PlayoutOptions { get; set; } = new PlayoutOptions();
    public IEnumerable<GenerationResultItem> Generate(GenerationContext context, NodeContext? nodeContext = null)
    {
        var blockContext = new NodeContext
        {
            Name = Name,
            Logo = Logo ?? "",
            Sources = Sources,
            Transitions = Utilities.RetrieveTransitionSlots(context, Transitions),
        };

        // Have the Block Context pull its opening and closing
        if (Sources.ContainsKey(TransitionSlot.BlockIntro))
        {
            var intro = MediaItemRetriever.GetMedia(context, Sources[TransitionSlot.BlockIntro]).FirstOrDefault();

            if(intro != null)
            {
                blockContext.UsedDuration += intro.Duration;
                blockContext.Intro = intro;
            }
        }
            
        if (Sources.ContainsKey(TransitionSlot.BlockOutro))
        {
            var outro = MediaItemRetriever.GetMedia(context, Sources[TransitionSlot.BlockOutro]).FirstOrDefault();

            if(outro != null)
            {
                blockContext.UsedDuration += outro.Duration;
                blockContext.Outro = outro;
            }
        }

        var results = new List<GenerationResultItem>();

        if(blockContext.Intro != null)
        {
            results.Add(new GenerationResultItem
            {
                MediaItem = blockContext.Intro,
                Type = TransitionSlot.BlockIntro,
                StartTime = 0,
                EndTime = blockContext.Intro.Duration
            });
        }

        if(PlayoutOptions != null && PlayoutOptions.ShuffleOption == ShuffleOptions.ShuffleBeforeRepeat)
        {
            Segments = Segments.OrderBy(x => Guid.NewGuid()).ToList();
        }

        if(PlayoutOptions != null && PlayoutOptions.RepeatCount > 1)
        {
            var repeatedSegments = RepeatExecutor.Execute(Segments, PlayoutOptions.RepeatCount);

            if(PlayoutOptions.ShuffleOption == ShuffleOptions.ShuffleDuringRepeat)
            {
                repeatedSegments = repeatedSegments.OrderBy(x => Guid.NewGuid()).ToList();
            }

            Segments = repeatedSegments.ToList();
        }

        if(PlayoutOptions != null && PlayoutOptions.ShuffleOption == ShuffleOptions.Shuffle)
        {
            Segments = Segments.OrderBy(x => Guid.NewGuid()).ToList();
        }

        foreach(var segment in Segments)
        {
            results.AddRange(segment.Generate(context, blockContext));
        }

        if(blockContext.Outro != null)
        {
            results.Add(new GenerationResultItem
            {
                MediaItem = blockContext.Outro,
                Type = TransitionSlot.BlockOutro,
                StartTime = 0,
                EndTime = blockContext.Outro.Duration
            });
        }

        // Add this blocks promos to the overall context
        if(Sources.ContainsKey(TransitionSlot.Promo))
        {
            context.PromoQueries.Add(Sources[TransitionSlot.Promo]);
        }

        return results;
    }
}
