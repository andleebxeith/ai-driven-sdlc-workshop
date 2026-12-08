namespace TaskApi;

public class TaskStore
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();

    public TaskItem Add(string title, TaskPriority priority = TaskPriority.Medium)
    {
        var task = new TaskItem { Title = title, Priority = priority };
        lock (_lock) { _tasks.Add(task); }
        return task;
    }

    public IReadOnlyList<TaskItem> List()
    {
        lock (_lock) { return _tasks.ToList(); }
    }

    public TaskItem? Complete(Guid id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is not null) task.IsCompleted = true;
            return task;
        }
    }
}
