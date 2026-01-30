namespace WebBlazorUI.Models;

public record UpdateTaskCardResultDto(
    bool Success,
    bool ConcurrencyFailure,
    string? ErrorMessage
);
