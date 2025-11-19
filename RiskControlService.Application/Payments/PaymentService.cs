using RiskControlService.Application.DTOs;
using RiskControlService.Application.Interfaces;
using RiskControlService.Domain.Payments;

namespace RiskControlService.Application.Payments;

/// <summary>
/// Default implementation of <see cref="IPaymentService"/>.
/// Contains application-level logic for payment operations.
/// </summary>
public sealed class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IRiskEvaluationRequestPublisher _riskPublisher;
    private readonly IIdempotencyService _idempotencyService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IRiskEvaluationRequestPublisher riskPublisher,
        IIdempotencyService idempotencyService)
    {
        _paymentRepository = paymentRepository;
        _riskPublisher = riskPublisher;
        _idempotencyService = idempotencyService;
    }

    /// <inheritdoc />
    public Task<CreatePaymentResponseDto> CreatePaymentAsync(
        CreatePaymentRequestDto request,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return CreatePaymentInternalAsync(request, cancellationToken);
        }

        return _idempotencyService.ExecuteAsync(
            idempotencyKey,
            ct => CreatePaymentInternalAsync(request, ct),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PaymentDetailsDto?> GetByExternalOperationIdAsync(
        Guid externalOperationId,
        CancellationToken cancellationToken)
    {
        var operation = await _paymentRepository
            .GetByExternalIdAsync(externalOperationId, cancellationToken)
            .ConfigureAwait(false);

        if (operation is null)
        {
            return null;
        }

        return new PaymentDetailsDto
        {
            ExternalOperationId = operation.ExternalOperationId,
            CreatedAt = operation.CreatedAt,
            UpdatedAt = operation.UpdatedAt,
            Status = operation.Status.ToString().ToLowerInvariant()
        };
    }

    /// <inheritdoc />
    public async Task ApplyRiskResultAsync(
        RiskEvaluationResultDto result,
        CancellationToken cancellationToken)
    {
        var operation = await _paymentRepository
            .GetByExternalIdAsync(result.ExternalOperationId, cancellationToken)
            .ConfigureAwait(false);

        if (operation is null)
        {
            // In a real system we would log this scenario.
            return;
        }

        var newStatus = MapRiskStatus(result.Status);
        operation.UpdateStatus(newStatus);

        await _paymentRepository.SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<CreatePaymentResponseDto> CreatePaymentInternalAsync(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var operation = new PaymentOperation(
            request.CustomerId,
            request.ServiceProviderId,
            request.PaymentMethodId,
            request.Amount);

        await _paymentRepository.AddAsync(operation, cancellationToken)
            .ConfigureAwait(false);

        await _paymentRepository.SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);

        var riskMessage = new RiskEvaluationRequestDto
        {
            ExternalOperationId = operation.ExternalOperationId,
            CustomerId = operation.CustomerId,
            Amount = operation.Amount
        };

        await _riskPublisher.PublishAsync(riskMessage, cancellationToken)
            .ConfigureAwait(false);

        return new CreatePaymentResponseDto
        {
            ExternalOperationId = operation.ExternalOperationId,
            Status = operation.Status.ToString().ToLowerInvariant(),
            CreatedAt = operation.CreatedAt
        };
    }

    private static PaymentStatus MapRiskStatus(string status)
    {
        return status.ToLowerInvariant() switch
        {
            "accepted" => PaymentStatus.Accepted,
            "denied" => PaymentStatus.Denied,
            _ => PaymentStatus.Denied
        };
    }
}