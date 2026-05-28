using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;

namespace ECommercePlatform.Core.Interfaces;

public interface IAtomicOrderFinalization
{
    Task<ErrorList> FinalizeOrderAsync(Order order, CancellationToken cancellationToken = default);
}