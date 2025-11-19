namespace RiskControlService.Application.DTOs;

/// <summary>
/// Represents the public view of a payment operation.
/// </summary>
public sealed class PaymentDetailsDto
{
    public Guid ExternalOperationId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public string Status { get; init; } = string.Empty;
}