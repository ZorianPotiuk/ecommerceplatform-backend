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

namespace ECommercePlatform.Logic.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductService> _logger;
    private readonly IProductImageStorageService _imageStorageService;
    private readonly IProductPreparationService _preparationService;
    

    public ProductService(IProductRepository productRepository, IProductPreparationService preparationService,
        ILogger<ProductService> logger ,IProductImageStorageService imageStorageService)
    {
        _productRepository = productRepository;
        _logger = logger;
        _imageStorageService = imageStorageService;
        _preparationService = preparationService;
    }

    public async Task<ApplicationResultDto<PagedResponseDto<Product>>> GetAll(
        int pageNumber,int pageSize,CancellationToken ct)
    {
        var validationErrors = ValidatePagination(pageNumber,pageSize);

        if (validationErrors.Any)
        {
            return ApplicationResultDto<PagedResponseDto<Product>>
                .Failure(ResultStatus.ValidationError,
                    ErrorResponseHelper.ToDictionary(validationErrors.Items));
        }

        var (products,totalCount) = await _productRepository.GetAllAsync(pageNumber,pageSize,ct);

        var result = new PagedResponseDto<Product>(
            products,
            totalCount,
            pageNumber,
            pageSize);

        _logger.LogInformation(
            "get products page {PageNumber}, count: {Count}, total count: {TotalCount}",
            pageNumber,
            products.Count,
            totalCount);

        return ApplicationResultDto<PagedResponseDto<Product>>
            .Success(result,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<PagedResponseDto<Product>>> GetAllByFilters(
        ProductFiltersDto request,CancellationToken ct)
    {
        var validationErrors = ValidateFilters(request);

        if (validationErrors.Any)
        {
            return ApplicationResultDto<PagedResponseDto<Product>>
                .Failure(ResultStatus.ValidationError,
                    ErrorResponseHelper.ToDictionary(validationErrors.Items));
        }

        var filters = ProductFiltersMapping.ToFilters(request);

        var (products,totalCount) = await _productRepository.GetAllByFiltersAsync(
            filters,
            request.PageNumber,
            request.PageSize,
            ct);

        var result = new PagedResponseDto<Product>(
            products,
            totalCount,
            request.PageNumber,
            request.PageSize);

        _logger.LogInformation(
            "get filtered products page {PageNumber}, count: {Count}, total count: {TotalCount}",
            request.PageNumber,
            products.Count,
            totalCount);

        return ApplicationResultDto<PagedResponseDto<Product>>
            .Success(result,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<PagedResponseDto<Product>>> GetByName(NameDto request,CancellationToken ct)
    {
        var validationErrors = ValidatePagination(request.PageNumber,request.PageSize);

        if (validationErrors.Any)
        {
            return ApplicationResultDto<PagedResponseDto<Product>>
                .Failure(ResultStatus.ValidationError,
                    ErrorResponseHelper.ToDictionary(validationErrors.Items));
        }

        var (products,totalCount) = await _productRepository.GetAllByNameAsync(
            request.Name,
            request.PageNumber,
            request.PageSize,
            ct);

        var result = new PagedResponseDto<Product>(
            products,
            totalCount,
            request.PageNumber,
            request.PageSize);

        _logger.LogInformation(
            "get products by name page {PageNumber}, count: {Count}, total count: {TotalCount}",
            request.PageNumber,
            products.Count,
            totalCount);

        return ApplicationResultDto<PagedResponseDto<Product>>
            .Success(result,ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> Create(ProductCreateDto productCreateDto, CancellationToken ct)
    {
        var productResult = await _preparationService.PrepareToAdd(productCreateDto, Category.GeneralProduct, ct); 
        
        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;
        
        try
        {
            await _productRepository.CreateAsync(product, ct);

            _logger.LogInformation("product created with id {ProductId}", product.Id);

            return ApplicationResultDto<Guid>.Success( product.Id, ResultStatus.SuccessCreated);
        }
        catch (Exception ex)
        {
            if (product.ImageUrl is not null)
                await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

            _logger.LogError(ex,"failed to create product with id {ProductId}", product.Id);

            return ApplicationResultDto<Guid>
                .Failure(ResultStatus.ServerError,
                    ErrorResponseHelper
                        .ToDictionary("general","Something went wrong. Please try again later."));
        }
    }

    public async Task<ApplicationResultDto<Product>> GetById(Guid id, CancellationToken ct)
    {
       var product = await _productRepository.GetByIdAsync(id,ct);
       
       _logger.LogInformation("try get product {ProductId}", id);
       
       return product is null ? 
           ApplicationResultDto<Product> .Failure(ResultStatus.NotFound, 
                   ErrorResponseHelper.ToDictionary("Product.Null", "not fount product with this id.")) : 
           ApplicationResultDto<Product>.Success(product,ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateAsync(ProductUpdateDto productUpdateDto, CancellationToken ct)
    {
        var productResult = await GetById(productUpdateDto.ProductId, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var productToUpdate = productResult.Value!;

        var productToUpdateResult = ProductFactory.BuildUpdated(productToUpdate, productUpdateDto);

        if (productToUpdateResult.IsFailure)
        {
            _logger.LogWarning("Product update failed due to validation errors.");

            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(productToUpdateResult.Error));
        }

        await _productRepository.UpdateAsync(productToUpdateResult.Value, ct);

        _logger.LogInformation("product {ProductId} successful updated", productToUpdateResult.Value.Id);

        return ApplicationResultDto<Guid>.Success(productToUpdateResult.Value.Id, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateStocksAsync(ProductUpdateStocksDto dto, CancellationToken ct)
    {
        var updated = await _productRepository.UpdateStocksAsync(dto.ProductId, dto.Stocks, ct);

        if (!updated)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.NotFound,
                ErrorResponseHelper.ToDictionary("ProductUpdateStocks.NotFound", "Product not found."));
        }

        return ApplicationResultDto<Guid>.Success(dto.ProductId, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> DeleteImageAsync(IdDto dto, CancellationToken ct)
    {
        var productResult = await GetById(dto.Id, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;
        
        if (product.ImageUrl is not null)
        {
            await _imageStorageService.DeleteAsync(product.ImageUrl, ct);
            
            await _productRepository.UpdateImageUrlAsync(product.Id, null, ct); 
            
            _logger.LogInformation("image deleted for product {ProductId}", product.Id);
        }
        return ApplicationResultDto<Guid>.Success(product.Id, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateImageAsync(ProductImageUpdateDto dto, CancellationToken ct)
    {
        var productResult = await GetById(dto.ProductId, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;

        await using var imageStream = dto.ImageStream;

        string savedImagePath = await _imageStorageService.SaveAsync(imageStream,dto.ImageFileName,ct);
        
        await _productRepository.UpdateImageUrlAsync(product.Id, savedImagePath, ct);
        
        if (product.ImageUrl is not null) 
            await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

        _logger.LogInformation( "image updated for product {ProductId} with path {ImagePath}",
            product.Id, savedImagePath);

        return ApplicationResultDto<Guid>.Success(product.Id, ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> DeleteAsync(IdDto dto, CancellationToken ct)
    {
        var productResult = await GetById(dto.Id, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;

        var deleted = await _productRepository.DeleteAsync(product.Id, ct);

        if (!deleted)
        {
            return ApplicationResultDto<Guid>.Failure( ResultStatus.Conflict,
                ErrorResponseHelper.ToDictionary("product.delete.conflict", 
                    "Cannot delete this product because it is used in order snapshots or not exist."));
        }

        if (product.ImageUrl is not null)
            await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

        _logger.LogInformation("product {ProductId} deleted", product.Id);

        return ApplicationResultDto<Guid>.Success(product.Id, ResultStatus.SuccessOk);
    }
    
    private  ErrorList ValidateFilters(ProductFiltersDto filtersDto)
    {
        var errors = new ErrorList();
        
        if (filtersDto.MinPrice <= 0m)
            errors.Add(new Error("product_filters.min.invalid","min price can't be 0"));

        if (filtersDto.MaxPrice <= 0m)
            errors.Add(new Error("product_filters.mix.invalid","max price can't be 0"));
        
        if (filtersDto.MinPrice > filtersDto.MaxPrice)
            errors.Add(new Error("product_filters.conflict","min price can't be grater that max"));
        
        var paginationErrors = ValidatePagination(filtersDto.PageNumber,filtersDto.PageSize);
        
        errors.AddRange(paginationErrors.Items);
        
        return errors;
    }
    
    private static ErrorList ValidatePagination(int pageNumber,int pageSize)
    {
        var errors = new ErrorList();

        if (pageNumber < 1)
        {
            errors.Add(new Error(
                "pagination.page_number.invalid",
                "page number must be at least 1"));
        }

        if (pageSize is < 1 or > 250)
        {
            errors.Add(new Error(
                "pagination.page_size.invalid",
                "page size must be between 1 and 250"));
        }

        return errors;
    }

}
