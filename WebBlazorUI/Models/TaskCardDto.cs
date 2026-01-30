namespace WebBlazorUI.Models;

public record TaskCardDto(
    Guid PublicId,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskCardStatus Status,
    string RowVersion
    );
