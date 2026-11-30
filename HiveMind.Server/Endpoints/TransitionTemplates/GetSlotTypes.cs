using System.Reflection;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HiveMind.Server.Endpoints.TransitionTemplates;

public class GetSlotTypes
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/slot-types", Handle)
            .WithName("GetAllSlotTypes");
    }

    private static Boolean isUserDefinable(Domain.Enums.TransitionSlot slot)
    {
        var member = typeof(Domain.Enums.TransitionSlot).GetMember(slot.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<Domain.Enums.UserDefinable>()?._userDefinable ?? false;
    }

    public record Response(Dictionary<int, string> Slots);

    public static Results<Ok<Response>, NotFound<string>> Handle()
    {
        return TypedResults.Ok(new Response(
            Enum.GetValues<Domain.Enums.TransitionSlot>()
               .Where(isUserDefinable).ToDictionary(t => (int)t, t => t.ToString())));
    }
}
