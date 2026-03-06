using RobotControllerApi.Models;

namespace RobotControllerApi.Repositories;

public interface IMapRepository
{
    IEnumerable<Map> GetAll();
    IEnumerable<Map> GetSquareMaps();
    Map? GetById(int id);
    Map Add(Map map);
    bool Update(Map map);
    bool Delete(int id);
    int GetNextId();
}
