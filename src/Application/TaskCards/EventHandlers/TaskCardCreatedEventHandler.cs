using Microsoft.Extensions.Logging;
using TaskMannagerCA.Domain.Events;

namespace TaskMannagerCA.Application.TaskCards.EventHandlers;

public class TaskCardCreatedEventHandler(ILogger<TaskCardCreatedEventHandler> _logger) 
    : INotificationHandler<TaskCardCreatedEvent>
{
    public Task Handle(TaskCardCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Task created: {notification.Item.Title}");
        return Task.CompletedTask;
    }
}
