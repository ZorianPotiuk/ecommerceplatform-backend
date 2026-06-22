using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Orders;

public interface IOrderService
{
    Task<ApplicationResultDto<CreateCheckoutResponseDto>> CreateCheckout(
        CreateCheckoutRequestDto request, Guid userId, CancellationToken ct);

    Task<ApplicationResultDto<Guid>> CancelCheckout(Guid userId ,CancellationToken ct);
}