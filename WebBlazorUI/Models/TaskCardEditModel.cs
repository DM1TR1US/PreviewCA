namespace WebBlazorUI.Models;

public sealed class TaskCardEditModel
{
    public Guid PublicId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskCardStatus Status { get; set; }
    public string RowVersion { get; set; } = "";
}
