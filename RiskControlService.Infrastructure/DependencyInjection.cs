using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RiskControlService.Application.Interfaces;
using RiskControlService.Infrastructure.Idempotency;
using RiskControlService.Infrastructure.Kafka;
using RiskControlService.Infrastructure.Persistence;
using RiskControlService.Infrastructure.Repositories;

namespace RiskControlService.Infrastructure;

/// <summary>
/// Registers infrastructure services in the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RiskControlDatabase");

        services.AddDbContext<RiskControlDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IIdempotencyService, EfCoreIdempotencyService>();
        services.AddScoped<IRiskEvaluationRequestPublisher, KafkaRiskEvaluationRequestPublisher>();
        services.AddSingleton<IRiskEvaluationResponsePublisher, KafkaRiskEvaluationResponsePublisher>();

        return services;
    }
}