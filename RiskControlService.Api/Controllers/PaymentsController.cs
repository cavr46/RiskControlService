using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskControlService.Application.DTOs;
using RiskControlService.Application.Interfaces;

namespace RiskControlService.Api.Controllers;

/// <summary>
/// Exposes operations to create and query payments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class PaymentsController : ControllerBase
{
    private const string IdempotencyHeaderName = "Idempotency-Key";
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Creates a new payment operation and triggers risk evaluation.
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(CreatePaymentResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreatePaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var idempotencyKey = Request.Headers[IdempotencyHeaderName].FirstOrDefault();

        var result = await _paymentService.CreatePaymentAsync(
                request,
                idempotencyKey,
                cancellationToken)
            .ConfigureAwait(false);

        return Created(
            $"/api/payments/{result.ExternalOperationId}",
            result);
    }

    /// <summary>
    /// Gets the current status of a payment operation.
    /// </summary>
    [HttpGet("{externalOperationId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(PaymentDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByExternalOperationIdAsync(
        Guid externalOperationId,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByExternalOperationIdAsync(
                externalOperationId,
                cancellationToken)
            .ConfigureAwait(false);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment);
    }
}