using Confluent.Kafka;
using Microsoft.Extensions.Options;
using RiskControlService.Application.DTOs;
using RiskControlService.Application.Interfaces;
using RiskControlService.Domain.Payments;
using RiskControlService.Infrastructure.Kafka;
using System.Text.Json;

namespace RiskControlService.Worker.Workers;

/// <summary>
/// Orchestrates the complete risk evaluation workflow:
/// - Consumes evaluation requests from Kafka
/// - Applies business rules
/// - Publishes results
/// - Consumes responses and updates the database
/// </summary>
public sealed class RiskEvaluationRequestWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RiskEvaluationRequestWorker> _logger;
    private readonly KafkaSettings _settings;
    private readonly IRiskEvaluationService _riskEvaluationService;
    private readonly IRiskEvaluationResponsePublisher _responsePublisher;

    public RiskEvaluationRequestWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<KafkaSettings> options,
        ILogger<RiskEvaluationRequestWorker> logger,
        IRiskEvaluationService riskEvaluationService,
        IRiskEvaluationResponsePublisher responsePublisher)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = options.Value;
        _riskEvaluationService = riskEvaluationService;
        _responsePublisher = responsePublisher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("RiskEvaluationWorker is initializing...");

            // Consumer for requests
            var requestConfig = new ConsumerConfig
            {
                BootstrapServers = _settings.BootstrapServers,
                GroupId = _settings.ConsumerGroupId + "-request",
                AutoOffsetReset = AutoOffsetReset.Latest,
                EnableAutoCommit = true,
                SessionTimeoutMs = 30000
            };

            using var requestConsumer = new ConsumerBuilder<string, string>(requestConfig)
                .SetErrorHandler((_, error) => _logger.LogError($"Request consumer error: {error.Reason}"))
                .Build();

            requestConsumer.Subscribe(_settings.RiskEvaluationRequestTopic);

            // Consumer for responses
            var responseConfig = new ConsumerConfig
            {
                BootstrapServers = _settings.BootstrapServers,
                GroupId = _settings.ConsumerGroupId + "-response",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true,
                SessionTimeoutMs = 30000
            };

            using var responseConsumer = new ConsumerBuilder<string, string>(responseConfig)
                .SetErrorHandler((_, error) => _logger.LogError($"Response consumer error: {error.Reason}"))
                .Build();

            responseConsumer.Subscribe(_settings.RiskEvaluationResponseTopic);

            _logger.LogInformation("RiskEvaluationWorker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Poll requests
                    var requestResult = requestConsumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (requestResult?.Message != null)
                    {
                        await ProcessRequestAsync(requestResult.Message.Value, stoppingToken);
                    }

                    // Poll responses
                    var responseResult = responseConsumer.Consume(TimeSpan.FromMilliseconds(100));
                    if (responseResult?.Message != null)
                    {
                        await ProcessResponseAsync(responseResult.Message.Value, stoppingToken);
                    }
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Consume error");
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RiskEvaluationWorker fatal error");
        }
        finally
        {
            _logger.LogInformation("RiskEvaluationWorker stopped");
        }
    }

    private async Task ProcessRequestAsync(string payload, CancellationToken cancellationToken)
    {
        var request = JsonSerializer.Deserialize<RiskEvaluationRequestDto>(payload);
        if (request is null)
        {
            _logger.LogWarning("Invalid request payload");
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var today = DateTime.UtcNow.Date;
        var dbContext = scope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.RiskControlDbContext>();

        var customerDailyTotal = dbContext.PaymentOperations
            .Where(p => p.CustomerId == request.CustomerId && p.CreatedAt >= today)
            .Sum(p => p.Amount);

        _logger.LogInformation(
            "Evaluating payment - Amount: {Amount}, Daily Total: {DailyTotal}",
            request.Amount,
            customerDailyTotal);

        var status = _riskEvaluationService.Evaluate(request.Amount, customerDailyTotal);
        var statusString = status == PaymentStatus.Accepted ? "accepted" : "denied";

        var response = new RiskEvaluationResultDto
        {
            ExternalOperationId = request.ExternalOperationId,
            Status = statusString
        };

        _logger.LogInformation(
            "Publishing response - OperationId: {OperationId}, Status: {Status}",
            request.ExternalOperationId,
            statusString);

        await _responsePublisher.PublishAsync(response, cancellationToken);
    }

    private async Task ProcessResponseAsync(string payload, CancellationToken cancellationToken)
    {
        var response = JsonSerializer.Deserialize<RiskEvaluationResultDto>(payload);
        if (response is null)
        {
            _logger.LogWarning("Invalid response payload");
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

        try
        {
            await paymentService.ApplyRiskResultAsync(response, cancellationToken);

            _logger.LogInformation(
                "Risk result applied - OperationId: {OperationId}, Status: {Status}",
                response.ExternalOperationId,
                response.Status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying risk result");
        }
    }
}