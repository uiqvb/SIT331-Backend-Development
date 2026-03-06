using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

List<RobotCommand> commands = new List<RobotCommand>()
{
    new RobotCommand(1, "LEFT",  false),
    new RobotCommand(2, "RIGHT", false),
    new RobotCommand(3, "PLACE", false),
    new RobotCommand(4, "MOVE",  true)
};

RobotMap map = new RobotMap(5, 5);



app.MapGet("/", () =>
{
    return Results.Ok("Hello, Robot!");
});

// GET /robot-commands -> Array of robot commands
app.MapGet("/robot-commands", () =>
{
    return Results.Ok(commands);
});

// GET /robot-commands/move -> Array of robot commands that move the robot
app.MapGet("/robot-commands/move", () =>
{
    List<RobotCommand> move_commands = new List<RobotCommand>();

    for (int i = 0; i < commands.Count; i++)
    {
        if (commands[i].IsMoveCommand)
        {
            move_commands.Add(commands[i]);
        }
    }

    return Results.Ok(move_commands);
});

// GET /robot-commands/{id} -> Robot command (or 404)
app.MapGet("/robot-commands/{id:int}", (int id) =>
{
    RobotCommand? found = null;

    for (int i = 0; i < commands.Count; i++)
    {
        if (commands[i].Id == id)
        {
            found = commands[i];
            break;
        }
    }

    if (found == null) return Results.NotFound();
    return Results.Ok(found);
});

// POST /robot-commands -> Add a new command (returns created RobotCommand)
app.MapPost("/robot-commands", (RobotCommandCreateRequest request) =>
{
    if (request == null) return Results.BadRequest();

    string name = (request.Name ?? "").Trim();
    if (name.Length == 0)
        return Results.BadRequest(new { error = "Name must not be empty." });

    // Check name uniqueness (case-insensitive)
    for (int i = 0; i < commands.Count; i++)
    {
        if (string.Equals(commands[i].Name, name, StringComparison.OrdinalIgnoreCase))
        {
            return Results.Conflict(new { error = "A command with that name already exists." });
        }
    }

    // Generate next id
    int max_id = 0;
    for (int i = 0; i < commands.Count; i++)
    {
        if (commands[i].Id > max_id) max_id = commands[i].Id;
    }
    int next_id = (max_id == 0) ? 1 : (max_id + 1);

    RobotCommand created = new RobotCommand(
        next_id,
        name.ToUpperInvariant(),
        request.IsMoveCommand
    );

    commands.Add(created);

    // 201 Created + Location header + created resource in body
    return Results.Created($"/robot-commands/{created.Id}", created);
});

// PUT /robot-commands/{id} -> Update existing robot command (returns 204 or 404)
app.MapPut("/robot-commands/{id:int}", (int id, RobotCommandUpdateRequest request) =>
{
    if (request == null) return Results.BadRequest();

    int index = -1;
    for (int i = 0; i < commands.Count; i++)
    {
        if (commands[i].Id == id)
        {
            index = i;
            break;
        }
    }

    if (index == -1) return Results.NotFound();

    string name = (request.Name ?? "").Trim();
    if (name.Length == 0)
        return Results.BadRequest(new { error = "Name must not be empty." });

    // Name uniqueness check excluding current command
    for (int i = 0; i < commands.Count; i++)
    {
        if (commands[i].Id == id) continue;

        if (string.Equals(commands[i].Name, name, StringComparison.OrdinalIgnoreCase))
        {
            return Results.Conflict(new { error = "A different command with that name already exists." });
        }
    }

    RobotCommand updated = new RobotCommand(
        id,
        name.ToUpperInvariant(),
        request.IsMoveCommand
    );

    commands[index] = updated;

    // Task sheet says Response body: None
    return Results.NoContent(); // 204
});

// GET /robot-map -> Map details (e.g. its size)
app.MapGet("/robot-map", () =>
{
    return Results.Ok(map);
});

// GET /robot-map/{coordinates} -> True if within bounds else false
// coordinates format: x-y (e.g. 0-0, 3-5)
app.MapGet("/robot-map/{coordinates}", (string coordinates) =>
{
    bool ok = TryParseCoordinates(coordinates, out int x, out int y);

    if (!ok)
    {
        return Results.BadRequest(new { error = "Coordinates must be in the form x-y, e.g. 3-5." });
    }

    bool in_bounds =
        (x >= 0) && (x < map.Width) &&
        (y >= 0) && (y < map.Height);

    return Results.Ok(in_bounds);
});

// PUT /robot-map -> Update map size (Response body: None)
app.MapPut("/robot-map", (RobotMapUpdateRequest request) =>
{
    if (request == null) return Results.BadRequest();

    if (request.Width <= 0 || request.Height <= 0)
    {
        return Results.BadRequest(new { error = "Width and Height must be > 0." });
    }

    map = new RobotMap(request.Width, request.Height);

    return Results.NoContent(); // 204
});

app.Run();

// ---------------------------
// Helper
// ---------------------------
static bool TryParseCoordinates(string text, out int x, out int y)
{
    x = 0;
    y = 0;

    if (text == null) return false;

    string[] parts = text.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (parts.Length != 2) return false;

    bool x_ok = int.TryParse(parts[0], out x);
    bool y_ok = int.TryParse(parts[1], out y);

    return x_ok && y_ok;
}

// ---------------------------
// Models
// ---------------------------
public record RobotCommand(int Id, string Name, bool IsMoveCommand);

public record RobotMap(int Width, int Height);

public record RobotCommandCreateRequest(string Name, bool IsMoveCommand);

public record RobotCommandUpdateRequest(string Name, bool IsMoveCommand);

public record RobotMapUpdateRequest(int Width, int Height);
