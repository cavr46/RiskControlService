namespace RiskControlService.Application.DTOs;

/// <summary>
/// Represents the risk evaluation request to be sent to Kafka.
/// </summary>
public sealed class RiskEvaluationRequestDto
{
    public Guid ExternalOperationId { get; init; }
    public Guid CustomerId { get; init; }
    public decimal Amount { get; init; }
}