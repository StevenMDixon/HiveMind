namespace HiveMind.Server.HostedServices;

public enum State
{
    Idle,
    Running,
    Processing,
    Completed,
    Failed
}

public record BackgroundServiceStatusDto(
    State State,
    string? Message
);