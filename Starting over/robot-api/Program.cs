var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();

var commands = new[]
{
    "LEFT", "RIGHT", "PLACE", "MOVE"
};

app.MapGet("/", () => "Hello, Robot!");

app.MapGet("/robot-commands", () =>
{
    return commands;
});

app.Run();