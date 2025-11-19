namespace RiskControlService.Domain.Payments;

/// <summary>
/// Represents a customer payment operation awaiting risk evaluation.
/// </summary>
public class PaymentOperation
{
    public Guid ExternalOperationId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid ServiceProviderId { get; private set; }
    public int PaymentMethodId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Creates a new payment operation with initial status Evaluating.
    /// </summary>
    public PaymentOperation(
        Guid customerId,
        Guid serviceProviderId,
        int paymentMethodId,
        decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        ExternalOperationId = Guid.NewGuid();
        CustomerId = customerId;
        ServiceProviderId = serviceProviderId;
        PaymentMethodId = paymentMethodId;
        Amount = amount;

        Status = PaymentStatus.Evaluating;
        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    /// <summary>
    /// Updates the operation status and refreshes UpdatedAt.
    /// </summary>
    public void UpdateStatus(PaymentStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Required by EF Core. Do not use directly.
    /// </summary>
    public PaymentOperation() { }
}