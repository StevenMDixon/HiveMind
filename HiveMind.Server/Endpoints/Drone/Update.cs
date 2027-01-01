using HiveMind.Server.Domain.DroneManager;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints.Drone;

public class Update
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/", Handle)
            .WithName("Update");
    }

    public record UpdateRequest(int Id, string? HostName, string? Name, int? Slots, List<int>? Stations);

    public async static Task<Results<Ok, NoContent, ValidationProblem, NotFound>> Handle(
        IDroneService droneService, 
        IStationService stationService, 
        DroneManagerService droneManagerService,
    [FromBody] UpdateRequest updateRequest)
    {
        var drone = droneService.GetById(updateRequest.Id);

        if (drone == null)
        {
            return TypedResults.NotFound();
        }

        drone.HostName = updateRequest.HostName ?? drone.HostName;
        drone.Name = updateRequest.Name ?? drone.Name ;
        drone.StationSlots = updateRequest.Slots ?? drone.StationSlots;


        var stationsChanged = false;
        if(updateRequest.Stations != null)
        {
            var stations = stationService.GetByIds(updateRequest.Stations);

            drone.Stations = stations.ToList();
            stationsChanged = true;
        }

        droneService.Update(drone);

        if (stationsChanged)
        {
            await droneManagerService.ScheduleUpdatedAsync(new DroneManagerServiceStatusDto(
                $"Stations updated for drone {drone.Id}"
            ));
        }

        return TypedResults.Ok();
    }
}

