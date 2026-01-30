using TaskMannagerCA.Application.Common.Interfaces;
using TaskMannagerCA.Domain.Entities;

namespace TaskMannagerCA.Application.TaskCards.Queries.GetTaskCards;

public record GetTaskCardsQuery : IRequest<IReadOnlyList<TaskCardDto>>
{
};

public class GetTaskCardsHandler(IApplicationDbContext context)
    : IRequestHandler<GetTaskCardsQuery, IReadOnlyList<TaskCardDto>>
{
    public async Task<IReadOnlyList<TaskCardDto>> Handle(GetTaskCardsQuery request, CancellationToken cancellationToken)
    {
        return await context.TaskCards
            .AsNoTracking()
            .Select(el => new TaskCardDto(
                el.PublicId,
                el.Title,
                el.Description,
                el.DueDate,
                el.Status,
                el.RowVersion
            ))
            .ToListAsync(cancellationToken);
    }
}
