using RiskControlService.Application.DTOs;

namespace RiskControlService.Application.Interfaces;

/// <summary>
/// Application service that orchestrates payment use cases.
/// </summary>
public interface IPaymentService
{
    Task<CreatePaymentResponseDto> CreatePaymentAsync(
        CreatePaymentRequestDto request,
        string? idempotencyKey,
        CancellationToken cancellationToken);

    Task<PaymentDetailsDto?> GetByExternalOperationIdAsync(
        Guid externalOperationId,
        CancellationToken cancellationToken);

    Task ApplyRiskResultAsync(
        RiskEvaluationResultDto result,
        CancellationToken cancellationToken);
}