using Microsoft.AspNetCore.Mvc;
using RobotControllerApi.Services;
using RobotControllerApi.Models;   // <-- REQUIRED so RobotCommand is visible

namespace RobotControllerApi.Controllers;

[ApiController]
[Route("api/robot-commands")]
public class RobotCommandsController : ControllerBase
{
    private readonly RobotCommandService _service;

    public RobotCommandsController(RobotCommandService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
        => Ok(_service.GetAll());

    [HttpGet("move")]
    public IActionResult GetMove()
        => Ok(_service.GetMove());

    [HttpGet("{id:int}", Name = "GetRobotCommand")]
    public IActionResult GetById(int id)
    {
        var cmd = _service.GetById(id);
        return cmd == null ? NotFound() : Ok(cmd);
    }

    [HttpPost]
    public IActionResult Create([FromBody] RobotCommand body)
    {
        if (body == null) return BadRequest();

        try
        {
            var created = _service.Create(
                body.Name, body.IsMoveCommand, body.Description);

            return CreatedAtRoute("GetRobotCommand",
                new { id = created.Id }, created);
        }
        catch
        {
            return Conflict();
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] RobotCommand body)
    {
        if (body == null) return BadRequest();

        var success = _service.Update(
            id, body.Name, body.IsMoveCommand, body.Description);

        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
        => _service.Delete(id) ? NoContent() : NotFound();
}
