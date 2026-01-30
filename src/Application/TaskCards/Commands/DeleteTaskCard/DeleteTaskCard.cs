using TaskMannagerCA.Application.Common.Interfaces;

namespace TaskMannagerCA.Application.TaskCards.Commands.DeleteTaskCard;

public record DeleteTaskCardCommand(Guid PublicId) : IRequest;

public class DeleteTaskCardCommandHandler(IApplicationDbContext _context) : IRequestHandler<DeleteTaskCardCommand>
{
    public async Task Handle(DeleteTaskCardCommand request, CancellationToken cancellationToken)
    {
        var entity =  await _context.TaskCards
            .FirstOrDefaultAsync(el => el.PublicId == request.PublicId, cancellationToken);
        
        Guard.Against.NotFound(request.PublicId, entity);

        _context.TaskCards.Remove(entity);
        
        await _context.SaveChangesAsync(cancellationToken);
    }
}
