using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Entities;

namespace TaskManager.Infrastructure;

public class SqliteTaskRepository
{
    private AppDbContext _dbContext;
    
    public bool Add(PlannerTask task)
    {
        TaskEntity entity = ConvertToTaskEntity(task);

        try
        {
            _dbContext.Tasks.Add(entity);
            _dbContext.SaveChanges();
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    public PlannerTask? GetById(Guid id)
    {
        TaskEntity? task = _dbContext.Tasks.Find(id);

        if (task == null)
        {
            return null;
        }
        else
        {
            return ConvertToTask(task);
        }
    }

    private TaskEntity ConvertToTaskEntity(PlannerTask task)
    {
        return new TaskEntity
        {
            Id = task.Id,
            Name = task.Name,
            Description = task.Description,
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            Status = task.Status,
            LastUpdateTime = DateTime.UtcNow
        };
    }

    private PlannerTask ConvertToTask(TaskEntity task)
    {
        return PlannerTask.CreateFromDatabase(task.Id, task.Name, task.StartDate, task.EndDate, task.Status, task.Description,task.LastUpdateTime);
    }
}