using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Filters;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Core.Results;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using ECommercePlatform.Logic.Mappers;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Products.Books;

public class BookService : IBookService
{
    private readonly ILogger<BookService> _logger;
    private readonly IProductImageStorageService _imageStorageService;
    private readonly IBookRepository _bookRepository;
    private readonly IProductPreparationService _preparationService;

    public BookService(IBookRepository bookRepository, IProductPreparationService preparationService,
        ILogger<BookService> logger ,IProductImageStorageService imageStorageService)
    {
        _logger = logger;
        _bookRepository = bookRepository;
        _imageStorageService = imageStorageService;
        _preparationService = preparationService;
    }
    
    public async Task<ApplicationResultDto<Guid>> Create(BookCreateDto dto, CancellationToken ct)
    {
        var productResult = await  _preparationService.PrepareToAdd(dto.Product, Category.book, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;

        var bookResult = BookFactory.Create(product.Id, dto.Book);

        if (bookResult.IsFailure)
        {
            if (product.ImageUrl is not null)
                await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(bookResult.Error));
        }

        var book = bookResult.Value;

        try
        {
            await _bookRepository.CreateAsync(product, book, ct);

            _logger.LogInformation("book created with id {BookId}", book.Id);

            return ApplicationResultDto<Guid>.Success(book.Id, ResultStatus.SuccessCreated);
        }
        catch (Exception ex)
        {
            if (product.ImageUrl is not null)
                await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

            _logger.LogError(ex, "failed to create book with id {BookId}", book.Id);

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ServerError,
                ErrorResponseHelper.ToDictionary("general", "Something went wrong. Please try again later."));
        }
    }
    
    public async Task<ApplicationResultDto<BookWithProductDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _bookRepository.GetByIdAsync(id, ct);

        _logger.LogInformation("trying to get book with product by id {BookId}", id);
        
        if (result is null)
        {
            _logger.LogWarning("book with id {BookId} was not found", id);
            
            return ApplicationResultDto<BookWithProductDto>.Failure( ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary("Book.NotFound", "Book not found."));
        }

        var (book, product) = result.Value;

        var resultDto = new BookWithProductDto
        {
            Book = book,
            Product = product
        };

        return ApplicationResultDto<BookWithProductDto>.Success(resultDto, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<PagedResponseDto<Product>>> GetWithFiltersAsync(
        BookWithProductFiltersDto dto,CancellationToken ct)
    {
        var paginationErrors = ValidatePagination(
            dto.ProductFilters.PageNumber,
            dto.ProductFilters.PageSize);

        if (paginationErrors.Any)
        {
            return ApplicationResultDto<PagedResponseDto<Product>>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(paginationErrors.Items));
        }

        var bookFilters = dto.BookFilters is not null
            ? BookFiltersMapping.ToFilters(dto.BookFilters)
            : new BookFilters();

        var productFilters = ProductFiltersMapping.ToFilters(dto.ProductFilters);

        var (products,totalCount) = await _bookRepository.GetProductsByFiltersAsync(
            bookFilters,
            productFilters,
            dto.ProductFilters.PageNumber,
            dto.ProductFilters.PageSize,
            ct);

        var result = new PagedResponseDto<Product>(
            products,
            totalCount,
            dto.ProductFilters.PageNumber,
            dto.ProductFilters.PageSize);

        _logger.LogInformation(
            "get books page {PageNumber}, count: {Count}, total count: {TotalCount}",
            dto.ProductFilters.PageNumber,
            products.Count,
            totalCount);
        
        return ApplicationResultDto<PagedResponseDto<Product>>
            .Success(result,ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> DeleteGenreAsync(Guid bookId, string genre, CancellationToken ct)
    {
        var deleted = await _bookRepository.DeleteGenreAsync(bookId, genre, ct);

        if (!deleted)
        {
            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary("BookGenre.Delete.NotFound", "Genre was not found in the book."));
        }

        _logger.LogInformation("genre {Genre} was successfully deleted from book {BookId}", genre, bookId);

        return ApplicationResultDto<Guid>.Success(bookId, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> AddGenreAsync(Guid bookId, string genre, CancellationToken ct)
    {
        await _bookRepository.AddGenreAsync(bookId, genre, ct);

        _logger.LogInformation("genre {Genre} was successfully added to book {BookId}", genre, bookId);

        return ApplicationResultDto<Guid>.Success(bookId, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateAsync(BookUpdateDto dto, CancellationToken ct)
    {
        _logger.LogInformation("trying to update book {BookId}", dto.BookId);

        var bookResult = await GetById(dto.BookId, ct);

        if (!bookResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(bookResult.Status, bookResult.Errors!);

        var currentBook = bookResult.Value!.Book;

        var updatedBookResult = BookFactory.BuildUpdated(currentBook, dto);

        if (updatedBookResult.IsFailure)
        {
            _logger.LogWarning("book update failed for book {BookId} due to validation errors", dto.BookId);

            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(updatedBookResult.Error));
        }

        await _bookRepository.UpdateAsync(updatedBookResult.Value, ct);

        _logger.LogInformation("book {BookId} was successfully updated", dto.BookId);

        return ApplicationResultDto<Guid>.Success(dto.BookId, ResultStatus.SuccessOk);
    }
    
    private static ErrorList ValidatePagination(int pageNumber,int pageSize)
    {
        var errors = new ErrorList();

        if (pageNumber < 1)
            errors.Add(new Error("pagination.page_number.invalid","page number must be at least 1"));

        if (pageSize is < 1 or > 250)
            errors.Add(new Error("pagination.page_size.invalid","page size must be between 1 and 250"));

        return errors;
    }
}