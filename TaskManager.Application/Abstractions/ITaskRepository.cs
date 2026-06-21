using TaskManager.Domain.Entities;

namespace Application.Abstractions;
    
public interface ITaskRepository
{
    IReadOnlyList<PlannerTask> GetTasks();
    PlannerTask? GetById(Guid id);
    bool Add(PlannerTask task);
    bool Update(PlannerTask task);
    bool Delete(Guid id);
    bool ExistsByName(string name, Guid? excludeId = null);
}