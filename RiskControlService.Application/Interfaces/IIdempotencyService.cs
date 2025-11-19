namespace RiskControlService.Application.Interfaces;

/// <summary>
/// Provides idempotent execution for operations identified by a key.
/// </summary>
public interface IIdempotencyService
{
    Task<TResponse> ExecuteAsync<TResponse>(
        string idempotencyKey,
        Func<CancellationToken, Task<TResponse>> action,
        CancellationToken cancellationToken);
}