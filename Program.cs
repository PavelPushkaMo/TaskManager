using System.Text.Json;
using TaskManager.Models;

var builder = WebApplication.CreateBuilder(args);

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Включаем Swagger (всегда)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Manager API v1");
    c.RoutePrefix = "swagger";
});

// Путь к JSON файлу
string filePath = Path.Combine("Data", "tasks.json");

// Вспомогательные функции
List<TaskModel> LoadTasks()
{
    if (!File.Exists(filePath))
    {
        Directory.CreateDirectory("Data");
        File.WriteAllText(filePath, "[]");
        return new List<TaskModel>();
    }
    
    var json = File.ReadAllText(filePath);
    return JsonSerializer.Deserialize<List<TaskModel>>(json) ?? new List<TaskModel>();
}

void SaveTasks(List<TaskModel> tasks)
{
    var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, json);
}

// GET /api/tasks - получить все задачи
app.MapGet("/api/tasks", () =>
{
    var tasks = LoadTasks();
    return Results.Ok(tasks);
});

// GET /api/tasks/{id} - получить задачу по ID
app.MapGet("/api/tasks/{id}", (int id) =>
{
    var tasks = LoadTasks();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    
    if (task == null)
        return Results.NotFound($"Задача с ID {id} не найдена");
    
    return Results.Ok(task);
});

// POST /api/tasks - создать задачу
app.MapPost("/api/tasks", (CreateTaskRequest request) =>
{
    var tasks = LoadTasks();
    
    int newId = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
    
    var newTask = new TaskModel
    {
        Id = newId,
        Title = request.Title,
        Description = request.Description,
        IsCompleted = false
    };
    
    tasks.Add(newTask);
    SaveTasks(tasks);
    
    return Results.Created($"/api/tasks/{newId}", newTask);
});

// PUT /api/tasks/{id} - обновить задачу
app.MapPut("/api/tasks/{id}", (int id, UpdateTaskRequest request) =>
{
    var tasks = LoadTasks();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    
    if (task == null)
        return Results.NotFound($"Задача с ID {id} не найдена");
    
    task.Title = request.Title;
    task.Description = request.Description;
    task.IsCompleted = request.IsCompleted;
    
    SaveTasks(tasks);
    
    return Results.Ok(task);
});

// DELETE /api/tasks/{id} - удалить задачу
app.MapDelete("/api/tasks/{id}", (int id) =>
{
    var tasks = LoadTasks();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    
    if (task == null)
        return Results.NotFound($"Задача с ID {id} не найдена");
    
    tasks.Remove(task);
    SaveTasks(tasks);
    
    return Results.NoContent();
});

// GET /api/tasks/completed - получить выполненные задачи
app.MapGet("/api/tasks/completed", () =>
{
    var tasks = LoadTasks();
    var completedTasks = tasks.Where(t => t.IsCompleted).ToList();
    return Results.Ok(completedTasks);
});

// Простой endpoint для проверки работы API
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

// DTOs
public record CreateTaskRequest(string Title, string Description);
public record UpdateTaskRequest(string Title, string Description, bool IsCompleted);