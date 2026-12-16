using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HiveMind.Server.Endpoints.TransitionTemplates;

public class GetAll
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/", Handle)
            .WithName("GetAllTransitionTemplates");
    }

    public record Transitions(int Id, string Name);

    public record Response(List<Transitions> Transitions, int CurrentPage, int PageSize, int DataCount);

    public record Parameters(
       string? Search,
       int? Page,
       int? Count
    );

    public static Results<Ok<Response>, NoContent, ValidationProblem> Handle(ITransitionTemplateService service, [AsParameters] Parameters filters)
    {
        var transitions = service.Get();

        var pageSize = filters.Count ?? 100;
        var currentPage = filters.Page ?? 1;
        
        if (filters.Search != null && filters.Search != string.Empty) transitions = transitions.Where(x => x.Name.ToLower().Contains(filters.Search.ToLower()));

        var dataCount = transitions.Count();

        return TypedResults.Ok(new Response(transitions.Select(x => new Transitions(x.Id, x.Name)).ToList(), currentPage, pageSize, dataCount));
    }
}
