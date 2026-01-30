namespace TaskMannagerCA.Application.TaskCards.Commands.UpdateTaskCard;

public sealed record UpdateTaskCardResult
{
    public bool Success { get; init; }
    public bool ConcurrencyFailure { get; init; }
    public string? ErrorMessage { get; init; }
    
    public static UpdateTaskCardResult Ok() => new() {Success = true};
    public static UpdateTaskCardResult Concurrency() => new() {ConcurrencyFailure = true};
    public static UpdateTaskCardResult Error(string message) => new() {Success = false, ErrorMessage = message};
};
