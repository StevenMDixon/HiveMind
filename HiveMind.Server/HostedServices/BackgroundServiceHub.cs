using HiveMind.Server.HostedServices;
using Microsoft.AspNetCore.SignalR;

namespace HiveMind.Server.Hubs;

public interface IBackgroundServiceClient
{
    Task ImportUpdated(BackgroundServiceStatusDto status);
    Task SchedulerUpdated(BackgroundServiceStatusDto status);
}

public class BackgroundServiceHub : Hub<IBackgroundServiceClient>
{
    
}