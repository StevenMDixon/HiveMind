using HiveMind.Server.Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HiveMind.Server.Endpoints.Enums;

public class RecurrenceOptions
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/recurrence-options");
        endpoints.MapGet("/", Handle).WithName("Get Recurrence Options");
    }

    public record Response(Dictionary<int, string> Types);

    public static Results<Ok<Response>, NotFound<string>> Handle()
    {
        return TypedResults.Ok(new Response(
            Enum.GetValues<RecurrenceType>()
               .ToDictionary(t => (int)t, t => t.ToString())));
    }
}
