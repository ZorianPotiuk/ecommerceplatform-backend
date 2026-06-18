namespace ECommercePlatform.Logic.Dtos;

public sealed class CheckoutItemDto
{
    public Guid ProductId { get; set; }

    public int Quantity { get; set; }
}