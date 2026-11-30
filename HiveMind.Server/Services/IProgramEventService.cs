using HiveMind.Server.Entities;

namespace HiveMind.Server.Services;

public interface IProgramEventService: IBaseService<ProgramEvent>
{
    public IEnumerable<ProgramEvent> GetUpComingEvents(int programStrategyID, DateTime currentDate);
}