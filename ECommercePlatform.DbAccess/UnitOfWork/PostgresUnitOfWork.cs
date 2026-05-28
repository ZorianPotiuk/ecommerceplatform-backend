using ECommercePlatform.Core.Results;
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

    internal async Task<ErrorList> ExecuteAtomicallyAsync(
        Func<ECommerceStorePostgreDbContext,CancellationToken, Task<ErrorList>> operation,
        CancellationToken ct = default)
    {
        ErrorList errorList = new();
        
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);
        try
        {
            _logger.LogInformation("PostgreSQL transaction started for atomic operation.");
            
            errorList = await operation(_dbContext,ct);

            if (errorList.Any)
            {
                await TryRollbackAsync(transaction, ct);
                
                return errorList;
            }
            
            await _dbContext.SaveChangesAsync(ct);
            
            await transaction.CommitAsync(ct);
            
            _logger.LogInformation("PostgreSQL atomic operation committed successfully.");
            
            return errorList;
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "PostgreSQL atomic operation failed.");
            
            await TryRollbackAsync(transaction, ct);
            
            errorList.Add(new Error(
                Code: "postgres.atomic_operation.failed",
                Message: "PostgreSQL atomic operation failed."));

            return errorList;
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