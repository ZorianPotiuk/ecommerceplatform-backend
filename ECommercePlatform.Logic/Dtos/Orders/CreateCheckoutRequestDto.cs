namespace ECommercePlatform.Logic.Dtos;

public sealed class CreateCheckoutRequestDto
{
    public IReadOnlyCollection<CheckoutItemDto> Items { get; set; } = [];

    public CheckoutDeliveryDto? Delivery { get; set; }
}