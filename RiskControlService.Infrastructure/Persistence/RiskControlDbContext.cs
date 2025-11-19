using Microsoft.EntityFrameworkCore;
using RiskControlService.Domain.Payments;
using RiskControlService.Infrastructure.Idempotency;

namespace RiskControlService.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for the RiskControl service.
/// </summary>
public sealed class RiskControlDbContext : DbContext
{
    public DbSet<PaymentOperation> PaymentOperations => Set<PaymentOperation>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    public RiskControlDbContext(DbContextOptions<RiskControlDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RiskControlDbContext).Assembly);
    }
}