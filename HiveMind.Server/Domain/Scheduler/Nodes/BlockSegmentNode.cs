using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler.DataRetrievers;
using HiveMind.Server.Domain.Scheduler.Executors;
using HiveMind.Server.Domain.Scheduler.Sources;
using static HiveMind.Server.Domain.Enums.QueryEnums;

namespace HiveMind.Server.Domain.Scheduler.Nodes;

public class SegmentPlayoutOptions
{
    public bool? FillDuration { get; set; } = false;
    public bool UseNameForTransitions { get; set; }
    public SplitterStrategy? splitterStrategy { get; set; } 
    public int? SplitInterval { get; set; }
}

public class BlockSegmentNode: INode
{
    public string Name { get; set; } = string.Empty;
    public string? Logo { get; set; } = string.Empty;
    public Dictionary<TransitionSlot, IDataSource>? Sources { get; set; }
    public Dictionary<TransitionType, int>? Transitions { get; set; }
    public required IDataRetriever Retriever { get; set; }
    public int Duration { get; set; }
    public SegmentPlayoutOptions PlayoutOptions {get; set;} = new SegmentPlayoutOptions();

    public IEnumerable<GenerationResultItem> Generate(GenerationContext context,  NodeContext? nodeContext)
    {
        var result = new List<GenerationResultItem>();

        var sContext = new NodeContext()
        {
            Duration = Duration * 60  * 1000,
            UsedDuration = nodeContext!.UsedDuration,
            Name = Name,
            UseNameForTransitions = PlayoutOptions.UseNameForTransitions,
            Sources = Utilities.ResolveSources(nodeContext?.Sources, this.Sources),
            Transitions = Transitions != null ? Utilities.RetrieveTransitionSlots(context, Transitions) : nodeContext!.Transitions
        };

        var customFilters = PlayoutOptions.UseNameForTransitions ? new List<(string, string, string)>(){(QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Contains.ToString(), Name)}: [];
        
        if (sContext.Sources.ContainsKey(TransitionSlot.ShowIntro))
        {
            sContext.Intro = MediaItemRetriever.GetMedia(context, sContext.Sources[TransitionSlot.ShowIntro], 1, customFilters).FirstOrDefault();
        }

        if (sContext.Sources.ContainsKey(TransitionSlot.ShowOutro))
        {
            sContext.Outro = MediaItemRetriever.GetMedia(context, sContext.Sources[TransitionSlot.ShowOutro], 1, customFilters).FirstOrDefault();
        }

        // Peel off show related durations from remaining duration
        sContext.UsedDuration += (sContext.Intro?.Duration ?? 0) + (sContext.Outro?.Duration ?? 0); 
        
        if (sContext.Intro != null) result.Add(new GenerationResultItem() { MediaItem = sContext.Intro, StartTime = 0, EndTime = sContext.Intro.Duration, Type = TransitionSlot.ShowIntro });

        var selectedItems = Enumerable.Empty<GenerationResultItem>();

        while(true)
        {
          var retrievedItems = Retriever.Retrieve(context);
          var retrievedDuration = retrievedItems.Sum(x => x.EndTime - x.StartTime);  

          if(sContext.UsedDuration + retrievedDuration > sContext.Duration || retrievedItems.Count() == 0)
              break;

          selectedItems = selectedItems.Concat(retrievedItems).ToList();
          sContext.UsedDuration += retrievedDuration;

          // if we arent filling the duration, break the loop
          if(PlayoutOptions.FillDuration.HasValue == true && !PlayoutOptions.FillDuration.Value || !PlayoutOptions.FillDuration.HasValue == true) break;
        }

        if(PlayoutOptions.splitterStrategy.HasValue) selectedItems = SplitterExecutor.Execute(selectedItems.ToList(), PlayoutOptions.splitterStrategy.Value, PlayoutOptions.SplitInterval);

        result.AddRange(BreakExecutor.Execute(context, sContext, selectedItems.ToList()));

        if (sContext.Outro != null) result.Add(new GenerationResultItem() { MediaItem = sContext.Outro , StartTime = 0, EndTime = sContext.Outro.Duration, Type = TransitionSlot.ShowOutro });

        return result;
    }
}
