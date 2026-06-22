namespace ECommercePlatform.Logic.Dtos;

public sealed class CreateCheckoutRequestDto
{
    public IReadOnlyCollection<CheckoutItemDto> Items { get; set; } = [];

    public required CheckoutDeliveryDto Delivery { get; set; } 
}