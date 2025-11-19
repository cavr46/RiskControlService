using RiskControlService.Domain.Payments;

namespace RiskControlService.Application.Interfaces;

/// <summary>
/// Defines persistence operations for payment entities.
/// </summary>
public interface IPaymentRepository
{
    Task AddAsync(PaymentOperation operation, CancellationToken cancellationToken);
    Task<PaymentOperation?> GetByExternalIdAsync(Guid externalOperationId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}