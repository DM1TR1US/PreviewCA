using TaskMannagerCA.Application.Common.Interfaces;
using TaskMannagerCA.Domain.Entities;
using TaskMannagerCA.Domain.Events;

namespace TaskMannagerCA.Application.TaskCards.Commands.CreateTaskCard;

public record CreateTaskCardCommand : IRequest<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
}

public class CreateTaskCardCommandHandler(IApplicationDbContext _context) : IRequestHandler<CreateTaskCardCommand, Guid>
{
    public async Task<Guid> Handle(CreateTaskCardCommand request, CancellationToken cancellationToken)
    {
        var entity = new TaskCard();
        
        entity.SetTitle(request.Title);
        entity.SetDescription(request.Description);
        entity.SetDueDate(request.DueDate);
        
        entity.AddDomainEvent(new TaskCardCreatedEvent(entity));
        
        _context.TaskCards.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return entity.PublicId;
    }
}
