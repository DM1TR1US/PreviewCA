using Microsoft.VisualBasic;
using TaskMannagerCA.Application.Common.Interfaces;
using TaskMannagerCA.Domain.Enums;
using TaskMannagerCA.Domain.Events;

namespace TaskMannagerCA.Application.TaskCards.Commands.UpdateTaskCard;

public record UpdateTaskCardCommand(
    Guid PublicId,
    string Title, 
    string? Description, 
    DateTime? DueDate,
    TaskCardStatus Status,
    byte[] RowVersion) : IRequest<UpdateTaskCardResult>;

public class UpdateTaskCardCommandHandler(IApplicationDbContext _context) : IRequestHandler<UpdateTaskCardCommand, UpdateTaskCardResult>
{
    public async Task<UpdateTaskCardResult> Handle(UpdateTaskCardCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TaskCards
            .FirstOrDefaultAsync(el => el.PublicId == request.PublicId, cancellationToken);
        
        Guard.Against.NotFound(request.PublicId, entity);
        
        _context.SetExpectedRowVersion(entity, request.RowVersion);
        
        entity.SetTitle(request.Title);
        entity.SetDescription(request.Description);
        entity.SetDueDate(request.DueDate);
        entity.SetStatus(request.Status);
        
        entity.AddDomainEvent(new TaskCardUpdatedEvent(entity));

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return UpdateTaskCardResult.Ok();
        }
        catch (DbUpdateConcurrencyException)
        {
            return UpdateTaskCardResult.Concurrency();
        }
    }
}
