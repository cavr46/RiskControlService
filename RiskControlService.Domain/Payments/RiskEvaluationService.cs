namespace RiskControlService.Domain.Payments;

/// <summary>
/// Contains pure business rules for risk evaluation of payments.
/// </summary>
public sealed class RiskEvaluationService : IRiskEvaluationService
{
    private const decimal MaxSinglePayment = 2000m;
    private const decimal DailyLimit = 5000m;

    /// <summary>
    /// Applies risk rules based on a single operation and the customer's
    /// accumulated daily amount.
    /// </summary>
    /// <param name="operationAmount">Amount of the current payment.</param>
    /// <param name="customerDailyTotal">Accumulated amount for the customer today.</param>
    /// <returns>PaymentStatus.Accepted or PaymentStatus.Denied.</returns>
    public PaymentStatus Evaluate(decimal operationAmount, decimal customerDailyTotal)
    {
        if (operationAmount > MaxSinglePayment)
            return PaymentStatus.Denied;

        if (customerDailyTotal + operationAmount > DailyLimit)
            return PaymentStatus.Denied;

        return PaymentStatus.Accepted;
    }
}