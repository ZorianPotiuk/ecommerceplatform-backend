using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Core.Interfaces;

public interface IAtomicOrderFinalization
{
    Task<Result> FinalizeOrderAsync(Order order, CancellationToken cancellationToken = default);
}