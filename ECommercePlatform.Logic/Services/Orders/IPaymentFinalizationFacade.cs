using ECommercePlatform.Core.Contracts.Providers.Payment;

namespace ECommercePlatform.Logic.Services.Orders;

public interface IPaymentFinalizationFacade
{
    Task FinalizePaymentAsync( PaymentCallbackRequest request, CancellationToken ct);
}