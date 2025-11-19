using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using RiskControlService.Application.DTOs;
using RiskControlService.Application.Interfaces;

namespace RiskControlService.Infrastructure.Kafka;

/// <summary>
/// Kafka implementation of <see cref="IRiskEvaluationResponsePublisher"/>.
/// </summary>
public sealed class KafkaRiskEvaluationResponsePublisher : IRiskEvaluationResponsePublisher
{
    private readonly KafkaSettings _settings;

    public KafkaRiskEvaluationResponsePublisher(IOptions<KafkaSettings> options)
    {
        _settings = options.Value;
    }

    public async Task PublishAsync(RiskEvaluationResultDto message, CancellationToken cancellationToken)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers
        };

        using var producer = new ProducerBuilder<string, string>(config).Build();

        var payload = JsonSerializer.Serialize(message);

        await producer.ProduceAsync(
            _settings.RiskEvaluationResponseTopic,
            new Message<string, string>
            {
                Key = message.ExternalOperationId.ToString(),
                Value = payload
            },
            cancellationToken);
    }
}