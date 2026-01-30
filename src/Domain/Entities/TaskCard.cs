namespace TaskMannagerCA.Domain.Entities;

public class TaskCard : BaseAuditableEntity
{
    public Guid PublicId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime? DueDate { get; private set; }
    public TaskCardStatus Status { get; private set; }
    
    public byte[] RowVersion { get; private set; } = [];

    public TaskCard()
    {
        PublicId = Guid.NewGuid();
        Status = TaskCardStatus.Created;
    }
    
    public TaskCard(string title, string? description = null, DateTime? dueDate = null)
    {
        SetTitle(title);
        
        PublicId = Guid.NewGuid();
        Description = description;
        DueDate = dueDate;
        Status = TaskCardStatus.Created;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty.", nameof(title));

        if (title.Length > 200)
            throw new ArgumentOutOfRangeException(nameof(title), title, $"title length must be less than {200}.");

        Title = title;
    }

    public void SetStatus(TaskCardStatus status)
    {
        if (Status == TaskCardStatus.Done)
            throw new InvalidOperationException("Task status cannot be changed after completion.");
        
        Status = status;
    }
    
    public void SetDescription(string? description) => Description = description;
    public void SetDueDate(DateTime? dueDate) => DueDate = dueDate;
    
}
