using HiveMind.Server.Entities;
using Microsoft.EntityFrameworkCore;
namespace HiveMind.Server.Services;

using HiveMind.Server.Domain.Enums;
using HiveMind.Server.QueryEngine;

public class QueryService(SqliteDBContext context) : BaseService<Query>(context), IQueryService
{
    public Query? GetQueryByID(int id)
    {
        return Get().AsNoTracking().Include(x => x.Filters).FirstOrDefault(x => x.Id == id);
    }

    public Query? GetQueryByName(string name)
    {
        return Get().AsNoTracking().FirstOrDefault(x => x.Name == name);
    }

    public ICollection<MediaItem> GetMediaItemsByQuery(Query query)
    {
        var queryRequest = new QueryRequest
        {
            Filters = query.Filters != null ? [.. query.Filters.Select(f => new FilterRule(f.Field, f.Operator, f.Value))] : []
        };

        var mediaItemsQuery = _context.MediaItems.AsQueryable();
        mediaItemsQuery = MediaQueryBuilder.Apply(mediaItemsQuery, queryRequest);

        return [.. mediaItemsQuery];
    }


    public ICollection<MediaItem> GetMediaItemsByQueryId(int queryId, List<(string, string, string)>? customFilters = null)
    {
        var query = Get().AsNoTracking().Include(x => x.Filters).FirstOrDefault(q => q.Id == queryId);
        
        if (query == null || query.Filters == null)
        {
            return Array.Empty<MediaItem>();
        }

        var queryRequest = new QueryRequest
        {
            Filters = [.. query.Filters.Select(f => new FilterRule(f.Field, f.Operator, f.Value))]
        };

        if(customFilters != null && customFilters.Count > 0)
        {
            queryRequest.Filters.AddRange([.. customFilters.Select(f => new FilterRule(Enum.Parse<QueryEnums.QueryAllowedFields>(f.Item1), Enum.Parse<QueryEnums.QueryAllowedOperators>(f.Item2), f.Item3))]);
        }

        var mediaItemsQuery = _context.MediaItems.AsQueryable();
        mediaItemsQuery = MediaQueryBuilder.Apply(mediaItemsQuery, queryRequest);

        return [.. mediaItemsQuery];
    }
}