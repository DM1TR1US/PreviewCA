using TaskMannagerCA.Domain.Enums;

namespace TaskMannagerCA.Application.TaskCards.Queries.GetTaskCards;

public record TaskCardDto(
    Guid PublicId,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskCardStatus Status,
    byte[] RowVersion
);
