using ECommercePlatform.Core.Models;

namespace ECommercePlatform.Logic.Dtos;

public sealed record BookWithProductDto
{
    public required Book Book { get; init; }
    public required Product Product { get; init; }
}