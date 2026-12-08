using System.Text.Json.Serialization;
using TaskApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
var app = builder.Build();

app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest(new { error = "Title is required." });

    if (!PriorityParser.TryParse(request.Priority, out var priority))
        return Results.BadRequest(new { error = "Priority must be Low, Medium or High." });

    var task = store.Add(request.Title.Trim(), priority);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapGet("/tasks", (TaskStore store) => Results.Ok(store.List()));

app.MapPost("/tasks/{id:guid}/complete", (Guid id, TaskStore store) =>
{
    var task = store.Complete(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});

app.Run();

// Makes Program visible to integration tests later.
public partial class Program { }
