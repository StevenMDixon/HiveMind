using HiveMind.Server.Domain.Enums;
using HiveMind.Server.HostedServices;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints;

public class SchedulerStatus
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("scheduler-status");
        endpoints.MapGet("/", Handle).WithName("GetSchedulerStatus");
    }

    public record SchedulerStatusResult(string State, string Message);

    public static Results<Ok<SchedulerStatusResult>, NotFound> Handle(SchedulerStatusService schedulerStatusService)
    {
        var currentStatus = schedulerStatusService.GetStatus();

        return TypedResults.Ok(new SchedulerStatusResult(currentStatus.State.ToString(), currentStatus.Message ?? ""));
    }
}
