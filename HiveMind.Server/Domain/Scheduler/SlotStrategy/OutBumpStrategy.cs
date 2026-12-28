using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler.Sources;
using HiveMind.Server.Entities;
using static HiveMind.Server.Domain.Enums.QueryEnums;

namespace HiveMind.Server.Domain.Scheduler.SlotStrategy;

public class OutBumpStrategy: ISlotStrategy
{
    public List<GenerationResultItem> Generate(GenerationContext context, IDataSource source, List<string> tags, int duration)
    {
        var bumpOutFilter = new List<(string, string, string)>
        {
            (QueryAllowedFields.Duration.ToString(), QueryAllowedOperators.LessThanEquals.ToString(), (duration).ToString()),
            (QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Equals.ToString(), context.Settings["Bump Out Tag"] ?? "Out"),
        };

        if(tags.Count > 0) bumpOutFilter.AddRange(tags.Select(x => (QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Contains.ToString(), x)));

        var bumpOut = MediaItemRetriever.GetMedia(context, source, 1, bumpOutFilter).FirstOrDefault();

        if (bumpOut == null)
        {
            bumpOutFilter[1] = (QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Equals.ToString(), context.Settings["Bump Generic Tag"] ?? "Generic");

            bumpOut = MediaItemRetriever.GetMedia(context, source, 1, bumpOutFilter).FirstOrDefault();

            return bumpOut == null ? [] : [new GenerationResultItem() { MediaItem = bumpOut, Type = TransitionSlot.OutBump, StartTime = 0, EndTime = bumpOut.Duration }];
        }

        // Try to get matching bump
        var bumpInFilter = new List<(string, string, string)>()
        {
            (QueryAllowedFields.Duration.ToString(), QueryAllowedOperators.LessThanEquals.ToString(), (duration - bumpOut.Duration).ToString()),
            (QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Equals.ToString(), context.Settings["Bump In Tag"] ?? "In")
        };

        // What are we using to determin a bump matches? @Todo: Implement logic to match bump in with bump out based on tags or other criteria
        if(tags.Count > 0) bumpInFilter.AddRange(tags.Select(x => (QueryAllowedFields.Tag.ToString(), QueryAllowedOperators.Contains.ToString(), x)));

        var bumpIn = MediaItemRetriever.GetMedia(context, source, 1, bumpInFilter).FirstOrDefault();

        var results = new List<GenerationResultItem>();

        if (bumpOut != null) results.Add(new GenerationResultItem() { MediaItem = bumpOut, Type = TransitionSlot.OutBump, StartTime = 0, EndTime = bumpOut.Duration });
        if (bumpIn != null) results.Add(new GenerationResultItem() { MediaItem = bumpIn, Type = TransitionSlot.InBump, StartTime = 0, EndTime = bumpIn.Duration });

        return results;
    }
}
