namespace TaskMannagerCA.Domain.Events;

public class TaskCardCreatedEvent(TaskCard item) : BaseEvent
{
    public TaskCard Item { get; } = item;
}
