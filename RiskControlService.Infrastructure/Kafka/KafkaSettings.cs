namespace RiskControlService.Infrastructure.Kafka;

/// <summary>
/// Represents basic Kafka settings.
/// </summary>
public sealed class KafkaSettings
{
    public string BootstrapServers { get; set; } = string.Empty;
    public string RiskEvaluationRequestTopic { get; set; } = "risk-evaluation-request";
    public string RiskEvaluationResponseTopic { get; set; } = "risk-evaluation-response";
    public string ConsumerGroupId { get; set; } = "risk-control-service";
}