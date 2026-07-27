namespace TaskFlow.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public Enums.TaskStatus Status { get; private set; }
    public Enums.Priority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private TaskItem() { Title = string.Empty; }

    public static TaskItem Create(string title, string? description, Enums.Priority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            Status = Enums.TaskStatus.Todo,
            Priority = priority,
            DueDate = dueDate,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        Title = title;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPriority(Enums.Priority priority)
    {
        Priority = priority;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkInProgress()
    {
        if (Status != Enums.TaskStatus.Todo)
            throw new InvalidOperationException("Only Todo tasks can be started.");

        Status = Enums.TaskStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkDone()
    {
        if (Status != Enums.TaskStatus.InProgress)
            throw new InvalidOperationException("Only InProgress tasks can be completed.");

        Status = Enums.TaskStatus.Done;
        UpdatedAt = DateTime.UtcNow;
    }
}
