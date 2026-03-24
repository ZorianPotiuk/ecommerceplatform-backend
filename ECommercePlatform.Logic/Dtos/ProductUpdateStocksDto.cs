namespace ECommercePlatform.Logic.Dtos;

public sealed record ProductUpdateStocksDto
{
    public Guid ProductId { get; init; }
    public int Stocks { get; init; }
}