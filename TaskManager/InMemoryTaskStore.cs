using System.Collections.Concurrent;
using Application.Abstractions;
using TaskManager.Domain.Entities;

namespace TaskManager;

public class InMemoryTaskStore : ITaskRepository
{
    
    private readonly ConcurrentDictionary<Guid, PlannerTask> _tasks = new();

    public bool Add(PlannerTask task)
    {
        if(ExistsByName(task.Name) == true)
            return false;

        _tasks[task.Id] = task;
        return true;
    }
    
    public PlannerTask? GetById(Guid id) => _tasks.GetValueOrDefault(id);

    public bool Update(PlannerTask task)
    {
        if (_tasks.ContainsKey(task.Id) == false)
            return false;
        
        if(ExistsByName(task.Name, task.Id) == true)
            return false;
        
        _tasks[task.Id] = task;
        return true;
    }

    public bool Delete(Guid id)
    {
        var result = _tasks.TryRemove(id, out _);
        
        return result;
    }

    public bool ExistsByName(string name, Guid? excludeId = null)
    {
        var taskExists = _tasks.Values.Any(task => task.Name == name && (excludeId == null || task.Id != excludeId));
        
        return taskExists;
    }

    public IReadOnlyList<PlannerTask> GetTasks()
    {
        return _tasks.Values.ToList();
    }
}