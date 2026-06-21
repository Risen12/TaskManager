namespace Application.Commands;

public record CreateTaskCommand
(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    TaskManager.Domain.Enums.MyTaskStatus Status,
    string Description = ""
);

public record UpdateTaskCommand
(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    TaskManager.Domain.Enums.MyTaskStatus Status,
    string Description = ""
);