namespace ECommercePlatform.Logic.Dtos;

public sealed class CreateCheckoutResponseDto
{
    public string PaymentUrl { get; set; } = string.Empty;

    public decimal FinalPrice { get; set; }
    
    public decimal DeliveryPrice { get; set; }

    public string Currency { get; set; } = string.Empty;
}