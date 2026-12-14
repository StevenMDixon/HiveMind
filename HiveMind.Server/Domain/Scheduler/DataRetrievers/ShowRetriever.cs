using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Entities;
using static HiveMind.Server.Domain.Enums.QueryEnums;

namespace HiveMind.Server.Domain.Scheduler.DataRetrievers;

public class ShowRetreiver: IDataRetriever
{
    public string ShowName { get; set; } = null!;

    public int? Season { get; set; }

    public int? Episode { get; set; }

    public IEnumerable<GenerationResultItem> Retrieve(GenerationContext context)
    {
        var results = new List<GenerationResultItem>();
        var filters = new List<(string, string, string)>(){("Show", "Equals", ShowName)};

        if(Season.HasValue) filters.Add(("SeasonNumber", "Equals", Season.Value.ToString()));
        if(Episode.HasValue) filters.Add(("EpisodeNumber", "Equals", Episode.Value.ToString()));

        var query = new Query
        {
            Id = 0,
            Name = ShowName,
            Type = QueryType.Show,
            Filters = [.. filters.Select(x => new QueryFilters(){Field = Enum.Parse<QueryAllowedFields>(x.Item1), Operator = Enum.Parse<QueryAllowedOperators>(x.Item2), Value=x.Item3})]
        };

        var possibleMedia = context.ScheduleDataProvider.Queries.GetMediaItemsByQuery(query);

        var media =  possibleMedia.OrderBy(r => Guid.NewGuid()).FirstOrDefault();

        if (media != null) results.Add(new GenerationResultItem { MediaItem = media, StartTime = 0, EndTime = media.Duration });

        return results;
    }
}