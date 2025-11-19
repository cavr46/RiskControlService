namespace RiskControlService.Application.DTOs;

/// <summary>
/// Represents the risk evaluation result received from Kafka.
/// </summary>
public sealed class RiskEvaluationResultDto
{
    public Guid ExternalOperationId { get; init; }
    public string Status { get; init; } = string.Empty; // "accepted" or "denied"
}