using HiveMind.Server.Domain.Enums;
using static HiveMind.Server.Domain.Enums.QueryEnums;
using HiveMind.Server.Domain.Scheduler.Sources;
using HiveMind.Server.Entities;

namespace HiveMind.Server.Domain.Scheduler.SlotStrategy;

public class DefaultStrategy(TransitionSlot Slot = TransitionSlot.Media): ISlotStrategy
{
    public List<GenerationResultItem> Generate(GenerationContext context, IDataSource source, List<string> tags, int duration)
    {
        var customFilter = new List<(string, string, string)>()
        {
            (QueryAllowedFields.Duration.ToString(), QueryAllowedOperators.LessThanEquals.ToString(), duration.ToString())
        };
        
        var mediaItems = MediaItemRetriever.GetMedia(context, source, 1, customFilter);

        return [.. mediaItems.Select(x => new GenerationResultItem() { MediaItem = x, Type = Slot, StartTime = 0, EndTime = x.Duration })];
    }
}
