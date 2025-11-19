namespace RiskControlService.Domain.Payments;

/// <summary>
/// Defines the contract for risk evaluation of payments.
/// </summary>
public interface IRiskEvaluationService
{
    /// <summary>
    /// Applies risk rules based on a single operation and the customer's
    /// accumulated daily amount.
    /// </summary>
    /// <param name="operationAmount">Amount of the current payment.</param>
    /// <param name="customerDailyTotal">Accumulated amount for the customer today.</param>
    /// <returns>PaymentStatus.Accepted or PaymentStatus.Denied.</returns>
    PaymentStatus Evaluate(decimal operationAmount, decimal customerDailyTotal);
}