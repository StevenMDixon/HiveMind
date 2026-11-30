using HiveMind.Server.Entities;

namespace HiveMind.Server.Services;

public interface IDroneService: IBaseService<Drone>
{
    public List<Drone> GetAll();
    public Drone? GetByHostName(string hostName);
    public Drone? GetById(int Id);
    public void Create(string name, string hostName, int stationSlots);
    public List<(string, string)> GetDroneSchedule(int droneId, DateOnly date);
}