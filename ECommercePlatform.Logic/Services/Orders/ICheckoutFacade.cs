using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Logic.Services.Orders;

public interface ICheckoutFacade
{
    Task<ApplicationResultDto<CreateCheckoutResponseDto>> CreateCheckout(
        CreateCheckoutRequestDto request , Guid userId , CancellationToken ct);
}