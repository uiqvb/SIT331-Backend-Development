using RobotControllerApi.Models;

namespace RobotControllerApi.Repositories;

public interface IRobotCommandRepository
{
    IEnumerable<RobotCommand> GetAll();
    IEnumerable<RobotCommand> GetMoveCommands();
    RobotCommand? GetById(int id);
    RobotCommand Add(RobotCommand command);
    bool Update(RobotCommand command);
    bool Delete(int id);
    bool NameExists(string name);
    int GetNextId();
}
