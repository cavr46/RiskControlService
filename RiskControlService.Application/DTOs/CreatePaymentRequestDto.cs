namespace RiskControlService.Application.DTOs;

/// <summary>
/// Represents the data required to create a payment operation.
/// </summary>
public sealed class CreatePaymentRequestDto
{
    public Guid CustomerId { get; init; }
    public Guid ServiceProviderId { get; init; }
    public int PaymentMethodId { get; init; }
    public decimal Amount { get; init; }
}