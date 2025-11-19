using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskControlService.Domain.Payments;

namespace RiskControlService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for PaymentOperation.
/// </summary>
public sealed class PaymentOperationConfiguration : IEntityTypeConfiguration<PaymentOperation>
{
    public void Configure(EntityTypeBuilder<PaymentOperation> builder)
    {
        builder.ToTable("PaymentOperations");

        builder.HasKey(p => p.ExternalOperationId);

        builder.Property(p => p.ExternalOperationId)
            .IsRequired();

        builder.Property(p => p.CustomerId)
            .IsRequired();

        builder.Property(p => p.ServiceProviderId)
            .IsRequired();

        builder.Property(p => p.PaymentMethodId)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired();
    }
}