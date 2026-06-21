using Application.Abstractions;
using TaskManager.Domain.Entities;

namespace Application.Services;

public abstract class TaskResult
{
    public PlannerTask? Task { get; init; }
    public string? Error { get; init; }
    public TaskErrorType ErrorType { get; init; }
    public bool IsSuccess => Error is null;
}

public sealed class CreateTaskResult :  TaskResult { }

public sealed class UpdateTaskResult : TaskResult { }

