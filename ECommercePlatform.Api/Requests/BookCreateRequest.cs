using ECommercePlatform.Logic.Dtos;

namespace ECommercePlatform.Api.Requests;

public sealed record BookCreateRequest
{
    public required ProductCreateRequest Product { get; init; }
    public required BookDto Book { get; init; }
}