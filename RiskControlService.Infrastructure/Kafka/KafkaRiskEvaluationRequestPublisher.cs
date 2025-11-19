using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using RiskControlService.Application.DTOs;
using RiskControlService.Application.Interfaces;

namespace RiskControlService.Infrastructure.Kafka;

/// <summary>
/// Kafka implementation of <see cref="IRiskEvaluationRequestPublisher"/>.
/// </summary>
public sealed class KafkaRiskEvaluationRequestPublisher : IRiskEvaluationRequestPublisher
{
    private readonly KafkaSettings _settings;

    public KafkaRiskEvaluationRequestPublisher(IOptions<KafkaSettings> options)
    {
        _settings = options.Value;
    }

    public async Task PublishAsync(RiskEvaluationRequestDto message, CancellationToken cancellationToken)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers
        };

        using var producer = new ProducerBuilder<string, string>(config).Build();

        var payload = JsonSerializer.Serialize(message);

        await producer.ProduceAsync(
            _settings.RiskEvaluationRequestTopic,
            new Message<string, string>
            {
                Key = message.ExternalOperationId.ToString(),
                Value = payload
            },
            cancellationToken);
    }
}