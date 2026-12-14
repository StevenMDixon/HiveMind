using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


namespace HiveMind.Server.Endpoints.Scheduler;

public class GetScheduleJson
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/result/{id:int}", Handle)
            .WithName("GetScheduleJson");
    }

    public record DroneScheduleResults(string ScheduleJson);

    public static Results<Ok<List<DroneScheduleResults>>, NoContent, ValidationProblem> Handle(ISchedulingService schedulingService, [FromRoute] int id)
    {

        var droneScheduleData = schedulingService.GetScheduleJson(id);

        if (string.IsNullOrEmpty(droneScheduleData))
        {
            return TypedResults.NoContent();
        }

        return TypedResults.Ok(new List<DroneScheduleResults> { new DroneScheduleResults(droneScheduleData) });
    }
}
