using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Logic.Dtos;

public sealed record ProductUpdateDto
{
    public Guid ProductId { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public decimal? Price { get; init; }
    public uint? WeightGrams { get; init; }
    public DimensionsDto? Dimensions { get; init; }
    
}
public sealed record DimensionsDto
{
    public ushort Length { get; init; }
    public ushort Width { get; init; }
    public ushort Height { get; init; }
}