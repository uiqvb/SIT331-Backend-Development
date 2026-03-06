using RobotControllerApi.Models;

namespace RobotControllerApi.Repositories;

public class InMemoryRobotCommandRepository : IRobotCommandRepository
{
    private static readonly List<RobotCommand> _commands = new()
    {
        new RobotCommand(1, "LEFT",  true,  DateTime.UtcNow, DateTime.UtcNow),
        new RobotCommand(2, "RIGHT", true,  DateTime.UtcNow, DateTime.UtcNow),
        new RobotCommand(3, "MOVE",  true,  DateTime.UtcNow, DateTime.UtcNow),
        new RobotCommand(4, "PLACE", false, DateTime.UtcNow, DateTime.UtcNow)
    };

    public IEnumerable<RobotCommand> GetAll() => _commands;

    public IEnumerable<RobotCommand> GetMoveCommands()
        => _commands.Where(c => c.IsMoveCommand);

    public RobotCommand? GetById(int id)
        => _commands.FirstOrDefault(c => c.Id == id);

    public RobotCommand Add(RobotCommand command)
    {
        _commands.Add(command);
        return command;
    }

    public bool Update(RobotCommand command)
    {
        var existing = GetById(command.Id);
        if (existing == null) return false;

        existing.Update(command.Name, command.IsMoveCommand, command.Description);
        return true;
    }

    public bool Delete(int id)
    {
        var cmd = GetById(id);
        if (cmd == null) return false;

        _commands.Remove(cmd);
        return true;
    }

    public bool NameExists(string name)
        => _commands.Any(c => c.Name == name);

    public int GetNextId()
        => _commands.Max(c => c.Id) + 1;
}
