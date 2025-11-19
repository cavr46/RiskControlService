using Microsoft.EntityFrameworkCore;
using RiskControlService.Application.Interfaces;
using RiskControlService.Domain.Payments;
using RiskControlService.Infrastructure.Persistence;

namespace RiskControlService.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IPaymentRepository"/>.
/// </summary>
public sealed class PaymentRepository : IPaymentRepository
{
    private readonly RiskControlDbContext _dbContext;

    public PaymentRepository(RiskControlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(PaymentOperation operation, CancellationToken cancellationToken)
    {
        await _dbContext.PaymentOperations.AddAsync(operation, cancellationToken)
            .ConfigureAwait(false);
    }

    public Task<PaymentOperation?> GetByExternalIdAsync(
        Guid externalOperationId,
        CancellationToken cancellationToken)
    {
        return _dbContext.PaymentOperations
            .FirstOrDefaultAsync(p => p.ExternalOperationId == externalOperationId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}