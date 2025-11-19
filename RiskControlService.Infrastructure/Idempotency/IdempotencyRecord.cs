namespace RiskControlService.Infrastructure.Idempotency;

/// <summary>
/// Represents a stored idempotent response.
/// </summary>
public sealed class IdempotencyRecord
{
    public Guid Id { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string ResponseData { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public IdempotencyRecord() { }

    public IdempotencyRecord(string key, string responseData)
    {
        Id = Guid.NewGuid();
        Key = key;
        ResponseData = responseData;
        CreatedAt = DateTime.UtcNow;
    }
}