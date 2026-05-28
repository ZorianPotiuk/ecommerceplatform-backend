using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.DbAccess.UnitOfWork.Transactions;

public class PostgresAtomicOrderFinalization : IAtomicOrderFinalization
{
    public Task<ErrorList> FinalizeOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}