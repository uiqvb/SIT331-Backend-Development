using RobotControllerApi.Models;
using RobotControllerApi.Repositories;

namespace RobotControllerApi.Services;

public class RobotCommandService
{
    private readonly IRobotCommandRepository _repo;

    public RobotCommandService(IRobotCommandRepository repo)
    {
        _repo = repo;
    }

    public IEnumerable<RobotCommand> GetAll() => _repo.GetAll();

    public IEnumerable<RobotCommand> GetMove() => _repo.GetMoveCommands();

    public RobotCommand? GetById(int id) => _repo.GetById(id);

    public RobotCommand Create(string name, bool isMove, string? desc)
    {
        if (_repo.NameExists(name))
            throw new InvalidOperationException("Duplicate command name");

        var now = DateTime.UtcNow;
        var command = new RobotCommand(
            _repo.GetNextId(), name, isMove, now, now, desc);

        return _repo.Add(command);
    }

    public bool Update(int id, string name, bool isMove, string? desc)
    {
        var cmd = new RobotCommand(id, name, isMove, DateTime.UtcNow, DateTime.UtcNow, desc);
        return _repo.Update(cmd);
    }

    public bool Delete(int id) => _repo.Delete(id);
}
