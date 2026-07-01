using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Entities;

public class TaskEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public MyTaskStatus  Status { get; set; }
    public DateTime LastUpdateTime  { get; set; }
}