using CSharpFunctionalExtensions;
using ECommercePlatform.Core.Contracts.Providers.Payment;

namespace ECommercePlatform.Core.Interfaces.Providers;

public interface IPaymentProvider
{
    Task<Result<CreatePaymentSessionResponse>> CreatePaymentSessionAsync
        (CreatePaymentSessionRequest request, CancellationToken ct = default);
}