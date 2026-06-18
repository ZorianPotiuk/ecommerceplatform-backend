using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.DbAccess.UnitOfWork;

internal sealed class PostgresUnitOfWork
{
    private readonly ECommerceStorePostgreDbContext _dbContext;
    private readonly  ILogger<PostgresUnitOfWork> _logger;

    public PostgresUnitOfWork(ECommerceStorePostgreDbContext dbContext,  ILogger<PostgresUnitOfWork> logger )
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    internal async Task<Result> ExecuteAtomicallyAsync(
        Func<ECommerceStorePostgreDbContext,CancellationToken,Task<Result>> operations,
        CancellationToken ct = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);
        try
        {
            _logger.LogInformation("PostgreSQL transaction started for atomic operation.");
            
            var operationResult = await operations(_dbContext, ct);

            if (operationResult.IsFailure)
            {
                await TryRollbackAsync(transaction, ct);
                return operationResult;
            }
            
            await _dbContext.SaveChangesAsync(ct);
            
            await transaction.CommitAsync(ct);
            
            _logger.LogInformation("PostgreSQL atomic operation committed successfully.");

            return Result.Success();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "PostgreSQL atomic operation failed.");
            
            await TryRollbackAsync(transaction, ct);

            return Result.Failure("PostgreSQL atomic operation failed.");
        }
    }
    
    private async Task TryRollbackAsync(IDbContextTransaction transaction, CancellationToken ct)
    {
        try
        {
            await transaction.RollbackAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "PostgreSQL transaction rollback failed.");
        }
    }
}