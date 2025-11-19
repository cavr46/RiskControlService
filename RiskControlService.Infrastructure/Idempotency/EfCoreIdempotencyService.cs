using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RiskControlService.Application.Interfaces;
using RiskControlService.Infrastructure.Persistence;

namespace RiskControlService.Infrastructure.Idempotency;

/// <summary>
/// EF Core based implementation of idempotent execution.
/// </summary>
public sealed class EfCoreIdempotencyService : IIdempotencyService
{
    private readonly RiskControlDbContext _dbContext;

    public EfCoreIdempotencyService(RiskControlDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TResponse> ExecuteAsync<TResponse>(
        string idempotencyKey,
        Func<CancellationToken, Task<TResponse>> action,
        CancellationToken cancellationToken)
    {
        var existing = await _dbContext.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == idempotencyKey, cancellationToken)
            .ConfigureAwait(false);

        if (existing is not null)
        {
            return JsonSerializer.Deserialize<TResponse>(existing.ResponseData)!;
        }

        var response = await action(cancellationToken).ConfigureAwait(false);

        var serialized = JsonSerializer.Serialize(response);

        var record = new IdempotencyRecord(idempotencyKey, serialized);
        _dbContext.IdempotencyRecords.Add(record);

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return response;
    }
}