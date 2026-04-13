namespace ECommercePlatform.Logic.Dtos;

public sealed record ProductImageUpdateDto
{
    public Guid ProductId { get; init; }
    public required Stream ImageStream { get; init; }
    public required string ImageFileName { get; init; }
}