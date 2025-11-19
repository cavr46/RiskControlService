namespace RiskControlService.Domain.Payments;

/// <summary>
/// Represents the status of a payment operation.
/// </summary>
public enum PaymentStatus
{
    Evaluating = 0,
    Accepted = 1,
    Denied = 2
}