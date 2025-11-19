using RiskControlService.Application.DTOs;

namespace RiskControlService.Application.Interfaces;

/// <summary>
/// Publishes risk evaluation responses to the message broker (Kafka).
/// </summary>
public interface IRiskEvaluationResponsePublisher
{
    Task PublishAsync(RiskEvaluationResultDto message, CancellationToken cancellationToken);
}