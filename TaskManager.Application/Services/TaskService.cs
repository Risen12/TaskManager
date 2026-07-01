using Application.Abstractions;
using Application.Commands;
using TaskManager.Domain.Entities;

namespace Application.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public IReadOnlyList<PlannerTask> GetTasks() => _taskRepository.GetTasks();
    
    public PlannerTask? GetById(Guid id) =>  _taskRepository.GetById(id);

    public CreateTaskResult Create(CreateTaskCommand command)
    {
        if (_taskRepository.ExistsByName(command.Name))
            return new CreateTaskResult { Error = "This task name already exists!", ErrorType =  TaskErrorType.TaskAlreadyAdded };

        var task = new PlannerTask(
            command.Name,
            command.StartDate,
            command.EndDate,
            command.Status,
            command.Description
        );

        if (_taskRepository.Add(task) == false)
            return new CreateTaskResult { Error = "Task already exists!" , ErrorType = TaskErrorType.TaskAlreadyAdded};

    return new CreateTaskResult { Task = task };
    }

    public UpdateTaskResult Update(UpdateTaskCommand command)
    {
        var task = _taskRepository.GetById(command.Id);

        if (task == null)
            return new UpdateTaskResult { Error = "Task not found", ErrorType = TaskErrorType.TaskNotFound};

        if (_taskRepository.ExistsByName(command.Name, task.Id))
            return new UpdateTaskResult { Error = "This task name already exists!", ErrorType = TaskErrorType.TaskAlreadyAdded };
        
        task.Update(
            command.Name,
            command.StartDate,
            command.EndDate,
            command.Status,
            command.Description
            );
        
        return new UpdateTaskResult { Task = task };
    }

    public bool Delete(Guid id)
    {
        return _taskRepository.Delete(id);
    }
}