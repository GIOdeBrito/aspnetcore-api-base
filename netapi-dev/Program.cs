var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello, You!");

app.MapGet("/time", () => new { time = DateTime.Now });

app.MapGet("/api", () =>
{
    return new { route = "v1", path = "/api" };
});

app.Run();