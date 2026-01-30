namespace TaskMannagerCA.Infrastructure.Data.Entities;

public class OutboxMessage
{
    public int Id { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public string Type { get; private set; } = default!;
    public string PayloadJson { get; private set; } = default!;

    public DateTime? ProcessedAtUtc { get; private set; }
    public int Attempts { get; private set; }
    public string? LastError { get; private set; }
    public string? CorrelationId { get; private set; }

    private OutboxMessage() { }

    public OutboxMessage(string type, string payloadJson, string? correlationId = null)
    {
        OccurredAtUtc = DateTime.UtcNow;
        Type = type;
        PayloadJson = payloadJson;
        CorrelationId = correlationId;
        Attempts = 0;
    }

    public void MarkProcessed() => ProcessedAtUtc = DateTime.UtcNow;

    public void MarkFailed(string error)
    {
        Attempts++;
        LastError = error;
    }
}
