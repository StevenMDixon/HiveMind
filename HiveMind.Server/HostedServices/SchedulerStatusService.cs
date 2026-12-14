using HiveMind.Server.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HiveMind.Server.HostedServices;

public class SchedulerStatusService(
    IHubContext<BackgroundServiceHub, IBackgroundServiceClient> hubContext)
{
    public BackgroundServiceStatusDto _current = new(
        State.Idle,
        ""
    );

    public BackgroundServiceStatusDto GetStatus() => _current;

    public async Task UpdateStatusAsync(BackgroundServiceStatusDto status)
    {
        _current = status;

        await hubContext.Clients.All.SchedulerUpdated(status);
    }
}