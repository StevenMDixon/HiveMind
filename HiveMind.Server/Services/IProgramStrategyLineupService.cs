using HiveMind.Server.Entities;

namespace HiveMind.Server.Services;

public interface IProgramStrategyLineupService: IBaseService<ProgramStrategyLineup>
{
    public ProgramStrategyLineup? GetProgramStrategyLineupById(int Id);
}