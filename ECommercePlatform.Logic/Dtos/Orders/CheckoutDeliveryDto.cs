using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed class CheckoutDeliveryDto
{
    public DeliveryMethod DeliveryMethod { get; set; }

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public AddressDto? Address { get; set; }

    public string? PickupPointCode { get; set; }
}