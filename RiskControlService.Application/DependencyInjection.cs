using Microsoft.Extensions.DependencyInjection;
using RiskControlService.Application.Interfaces;
using RiskControlService.Application.Payments;
using RiskControlService.Domain.Payments;

namespace RiskControlService.Application;

/// <summary>
/// Registers application layer services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddSingleton<IRiskEvaluationService, RiskEvaluationService>();
        return services;
    }
}