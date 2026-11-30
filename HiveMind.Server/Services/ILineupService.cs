using HiveMind.Server.Entities;

namespace HiveMind.Server.Services;

public interface ILineupService: IBaseService<Lineup>
{
    public Lineup? GetById(int Id);
}