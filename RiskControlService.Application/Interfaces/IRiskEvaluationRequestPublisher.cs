using RiskControlService.Application.DTOs;

namespace RiskControlService.Application.Interfaces;

/// <summary>
/// Publishes risk evaluation requests to the message broker (Kafka).
/// </summary>
public interface IRiskEvaluationRequestPublisher
{
    Task PublishAsync(RiskEvaluationRequestDto message, CancellationToken cancellationToken);
}