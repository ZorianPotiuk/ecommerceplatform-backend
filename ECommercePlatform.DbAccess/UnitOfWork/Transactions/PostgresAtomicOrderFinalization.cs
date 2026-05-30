using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.DbAccess.UnitOfWork.Transactions;

internal class PostgresAtomicOrderFinalization : IAtomicOrderFinalization
{
    private readonly PostgresUnitOfWork _unitOfWork;

    public PostgresAtomicOrderFinalization(PostgresUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public Task<Result> FinalizeOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

}