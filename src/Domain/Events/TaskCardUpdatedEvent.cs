namespace TaskMannagerCA.Domain.Events;

public class TaskCardUpdatedEvent(TaskCard item) : BaseEvent
{
    public TaskCard TaskCard { get; } = item;
}
