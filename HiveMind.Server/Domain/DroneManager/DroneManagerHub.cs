using Microsoft.AspNetCore.SignalR;

namespace HiveMind.Server.Domain.DroneManager;

public record DroneManagerServiceStatusDto(
    string Message
);

public interface IDroneManagerServiceClient
{
    // Incoming Commands
    Task RegisterDrone();

    // Outgoing Commands
    Task ScheduleUpdated(string message);
    Task Play();
    Task Pause();
    Task Stop();

    Task ReceiveMessage(string message);
}

public class DroneManagerHub : Hub<IDroneManagerServiceClient>
{
    public void ReceiveMessage(string message)
    {
        Console.WriteLine(message);
        // return Task.CompletedTask;
    }

    public void RegisterDrone(string hostname)
    {
        Console.WriteLine($"Drone registered: {hostname}");
        // return Task.CompletedTask;
    }
}

public class DroneManagerService(
    IHubContext<DroneManagerHub, IDroneManagerServiceClient> hubContext)
{
    public async Task ScheduleUpdatedAsync(DroneManagerServiceStatusDto status)
    {
        await hubContext.Clients.All.ScheduleUpdated(status.Message);
    }
    public async Task PlayAsync(string targetConnectionId)
    {
        await hubContext.Clients.Client(targetConnectionId).Play();
    }
    public async Task PauseAsync(string targetConnectionId)
    {
        await hubContext.Clients.Client(targetConnectionId).Pause();
    }
    public async Task StopAsync(string targetConnectionId)
    {
        await hubContext.Clients.Client(targetConnectionId).Stop();
    }
}