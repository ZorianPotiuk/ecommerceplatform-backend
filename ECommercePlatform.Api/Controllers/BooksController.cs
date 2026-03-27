using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Products.Books;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _bookService.GetById(id, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] BookCreateDto request, CancellationToken ct)
    {
        var result = await _bookService.Create(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost("filtered")]
    public async Task<IActionResult> GetByFilters([FromBody] BookWithProductFiltersDto request, CancellationToken ct)
    {
        var result = await _bookService.GetWithFiltersAsync(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] BookUpdateDto request, CancellationToken ct)
    {
        var result = await _bookService.UpdateAsync(request, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPatch("{bookId:guid}/genres")]
    public async Task<IActionResult> AddGenre(Guid bookId, [FromQuery] string genre, CancellationToken ct)
    {
        var result = await _bookService.AddGenreAsync(bookId, genre, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpDelete("{bookId:guid}/genres")]
    public async Task<IActionResult> DeleteGenre(Guid bookId, [FromQuery] string genre, CancellationToken ct)
    {
        var result = await _bookService.DeleteGenreAsync(bookId, genre, ct);

        return ApiResultMapper.ToActionResult(this, result);
    }
}