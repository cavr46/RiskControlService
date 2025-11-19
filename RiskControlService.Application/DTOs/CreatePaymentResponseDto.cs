namespace RiskControlService.Application.DTOs;

/// <summary>
/// Represents the result of a payment creation request.
/// </summary>
public sealed class CreatePaymentResponseDto
{
    public Guid ExternalOperationId { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}