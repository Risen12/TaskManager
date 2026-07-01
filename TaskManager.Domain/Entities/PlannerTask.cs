using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class PlannerTask
{
    private Guid _id;
    private string _name;
    private string _description;
    private DateTime _startDate;
    private DateTime _endDate;
    private MyTaskStatus _status;
    private DateTime _lastUpdateTime;

    public PlannerTask(string name, DateTime startDate, DateTime endDate, Enums.MyTaskStatus status, string description = "")
    {
        _id = Guid.NewGuid();
        _name = name;
        _description = description;
        _startDate = startDate;
        _endDate = endDate;
        _status = status;
        _lastUpdateTime = DateTime.UtcNow;

        ValidateData();
    }

    public static PlannerTask CreateFromDatabase(Guid id, string name, DateTime startDate, DateTime endDate, MyTaskStatus status, string description, DateTime lastUpdateTime)
    {
        PlannerTask task = new PlannerTask(name, startDate, endDate, status, description);
        task._id = id;
        task._lastUpdateTime =  lastUpdateTime;
        return task;
    }

    public string Name => _name;
    public string Description => _description;
    public DateTime StartDate => _startDate;
    public DateTime EndDate => _endDate;
    public MyTaskStatus Status => _status;
    public DateTime LastUpdateTime => _lastUpdateTime;
    public Guid Id => _id;


    public void Update(string name, DateTime startDate, DateTime endDate, MyTaskStatus status, string description = "")
    {
        _name = name;
        _startDate = startDate;
        _endDate = endDate;
        _status = status;
        _description = description;
        _lastUpdateTime = DateTime.UtcNow;
        
        ValidateData();
    }

    private void ValidateData()
    {
        if (string.IsNullOrEmpty(_name))
        {
            throw new ArgumentException("Name is can't be null or empty!");
        }

        if (_endDate < _startDate || _endDate < DateTime.Now)
        {
            throw new ArgumentException("End date must be after start date!");
        }
    }
}