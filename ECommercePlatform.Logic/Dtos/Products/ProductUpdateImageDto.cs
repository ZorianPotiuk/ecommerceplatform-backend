using Microsoft.AspNetCore.Http;

namespace ECommercePlatform.Logic.Dtos;

public sealed record ProductUpdateImageDto
{
    public Guid ProductId { get; init; }
    public required IFormFile Image { get; init; }
}