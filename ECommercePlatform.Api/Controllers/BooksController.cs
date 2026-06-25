using ECommercePlatform.Api.Auth;
using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Api.Requests;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Products.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _bookService.GetById(id, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> Create([FromForm] BookCreateRequest request, CancellationToken ct)
    {
        var dto = new BookCreateDto
        {
            Product = ProductRequestMapper.ToDto(request.Product),
            Book = request.Book
        };
        
        var result = await _bookService.Create(dto, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost("filtered")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetByFilters([FromBody] BookWithProductFiltersDto request, CancellationToken ct)
    {
        var result = await _bookService.GetWithFiltersAsync(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPatch]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> Update([FromBody] BookUpdateDto request, CancellationToken ct)
    {
        var result = await _bookService.UpdateAsync(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPatch("{bookId:guid}/genres")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> AddGenre(Guid bookId, [FromQuery] string genre, CancellationToken ct)
    {
        var result = await _bookService.AddGenreAsync(bookId, genre, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpDelete("{bookId:guid}/genres")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> DeleteGenre(Guid bookId, [FromQuery] string genre, CancellationToken ct)
    {
        var result = await _bookService.DeleteGenreAsync(bookId, genre, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }
}