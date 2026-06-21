using TaskManager.Domain.Enums;

namespace TaskManager.Contracts;

public record CreateTaskRequest(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    MyTaskStatus Status,
    string Description = "");