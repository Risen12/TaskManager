using Application.Abstractions;
using Application.Commands;
using Application.Services;
using TaskManager.Contracts;
using TaskManager.Domain.Entities;

namespace TaskManager;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton<ITaskRepository, InMemoryTaskStore>();
        builder.Services.AddSingleton<TaskService>();
        
        var app = builder.Build();
        
        app.MapGet("/api/tasks", (TaskService tasks) => tasks.GetTasks());

        app.MapGet("api/tasks/{id:guid}", (Guid id, TaskService tasks) =>
        {
            var task = tasks.GetById(id);

            if (task == null)
            {
                return Results.NotFound();
            }
            else
            {
                return Results.Ok(task);
            }
        });

        app.MapPost("/api/tasks", (CreateTaskRequest request, TaskService tasks) =>
        {
            var result = tasks.Create(new CreateTaskCommand(
                request.Name,
                request.StartDate,
                request.EndDate,
                request.Status,
                request.Description
                ));
            
            if (result.ErrorType == TaskErrorType.DuplicateName)
            {
                return Results.BadRequest(result.Error);
            }

            if (result.IsSuccess == false)
            {
                return Results.BadRequest();
            }

            return Results.Created($"/api/tasks/{result.Task.Id}", result.Task);

        });

        app.MapPut("/api/tasks/{id:guid}", (Guid id, UpdateTaskRequest request, TaskService tasks) =>
        {
            var task = tasks.GetById(id);

            if (task is null)
            {
                return Results.NotFound();
            }

            var result = tasks.Update(new UpdateTaskCommand(
                id,
                request.Name,
                request.StartDate,
                request.EndDate,
                request.Status,
                request.Description
            ));

            if (result.ErrorType == TaskErrorType.DuplicateName)
            {
                return Results.BadRequest(result.Error);
            }

            if (result.IsSuccess == false)
            {
                return  Results.BadRequest(result.Error);
            }

            return Results.Ok(task);
        });

        app.MapDelete("/api/tasks/{id:guid}", (Guid id) =>
        {
            var result = store.Delete(id);

            if (result == false)
            {
                return Results.NotFound();
            }
            
            return Results.NoContent();
        });
        
        app.Run();
    }
}