namespace TaskApi.Services;

public record TaskItem(int Id, string Title, bool IsCompleted);

public class TaskService
{
    private readonly List<TaskItem> _tasks = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> GetAll() => _tasks.AsReadOnly();

    public TaskItem Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty.", nameof(title));
        }

        var item = new TaskItem(_nextId++, title.Trim(), false);
        _tasks.Add(item);
        return item;
    }

    public bool Complete(int id)
    {
        var index = _tasks.FindIndex(t => t.Id == id);
        if (index == -1) return false;

        _tasks[index] = _tasks[index] with { IsCompleted = true };
        return true;
    }
}
