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

    public ProductService(IProductRepository productRepository, ILogger<ProductService> logger ,IProductImageStorageService imageStorageService)
    {
        _productRepository = productRepository;
        _logger = logger;
        _imageStorageService = imageStorageService;
    }

    public async Task<ApplicationResultDto<List<Product>>> GetAll(CancellationToken ct)
    {
        var products = await _productRepository.GetAllAsync(ct);
        
        _logger.LogInformation("get all products");
        return products.Count == 0 ?
            ApplicationResultDto<List<Product>>.SuccessNoContent() :
            ApplicationResultDto<List<Product>>.Success(products,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> Create(ProductDto productRequest, CancellationToken ct)
    {
        var productResult = ProductFactory.Create(productRequest, Category.GeneralProduct);

        if (productResult.IsFailure)
        {
            return ApplicationResultDto<Guid>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(productResult.Error));
        }

        var product = productResult.Value;
        string? savedImagePath = null;

        if (productRequest.Image is not null)
        {
            await using var imageStream = productRequest.Image.OpenReadStream();

            savedImagePath = await _imageStorageService.SaveAsync(
                imageStream,
                productRequest.Image.FileName,
                ct);

            _logger.LogInformation(
                "product image saved for product {ProductId} at {ImagePath}",
                product.Id,
                savedImagePath);

            if (!product.AddImageUrl(savedImagePath))
            {
                await _imageStorageService.DeleteAsync(savedImagePath, ct);

                _logger.LogWarning(
                    "failed to attach image path {ImagePath} to product {ProductId}",
                    savedImagePath,
                    product.Id);

                return ApplicationResultDto<Guid>
                    .Failure(ResultStatus.ValidationError,
                        ErrorResponseHelper
                            .ToDictionary("product_image","failed to attach image to product"));
            }
        }

        try
        {
            await _productRepository.CreateAsync(product, ct);

            _logger.LogInformation("product created with id {ProductId}", product.Id);

            return ApplicationResultDto<Guid>.Success( product.Id, ResultStatus.SuccessCreated);
        }
        catch (Exception ex)
        {
            await _imageStorageService.DeleteAsync(savedImagePath!, ct);

            _logger.LogError(
                ex,
                "failed to create product with id {ProductId}",
                product.Id);

            return ApplicationResultDto<Guid>
                .Failure(ResultStatus.ServerError,
                    ErrorResponseHelper
                        .ToDictionary("general","Something went wrong. Please try again later."));
        }
    }

    public async Task<ApplicationResultDto<Product>> GetById(Guid id, CancellationToken ct)
    {
       var product = await _productRepository.GetByIdAsync(id,ct);

       return product is null ? 
           ApplicationResultDto<Product> .Failure(ResultStatus.NotFound, 
                   ErrorResponseHelper.ToDictionary("ProductUpdate.Product.Null", "not fount product with this id.")) : 
           ApplicationResultDto<Product>.Success(product,ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<List<Product>>> GetAllByFilters( ProductFiltersDto request,CancellationToken ct)
    {
        var validResult = ValidateFilters(request);
        if (validResult.Any)
            return ApplicationResultDto<List<Product>>
                .Failure(ResultStatus.ValidationError, ErrorResponseHelper.ToDictionary(validResult.Items));

        var filters = ProductFiltersMapping.ToFilters(request);
        
        var products = await _productRepository.GetAllByFiltersAsync(filters,ct);
        
        _logger.LogInformation("get all products");
        return products.Count == 0 ?
            ApplicationResultDto<List<Product>>.SuccessNoContent() :
            ApplicationResultDto<List<Product>>.Success(products,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<List<Product>>> GetByName(NameDto request, CancellationToken ct)
    {
        var products = await _productRepository.GetAllByNameAsync(request.Name, ct);
        
        _logger.LogInformation("get all products");
        return products.Count == 0 ?
            ApplicationResultDto<List<Product>>.SuccessNoContent() :
            ApplicationResultDto<List<Product>>.Success(products,ResultStatus.SuccessOk);
    }
    
    public async Task<ApplicationResultDto<Guid>> UpdateAsync(ProductUpdateDto productUpdateDto, CancellationToken ct)
    {
        var productToUpdate = await _productRepository.GetByIdAsync(productUpdateDto.ProductId, ct);

        _logger.LogInformation("try get product {ProductId}", productUpdateDto.ProductId);

        if (productToUpdate is null)
        {
            return ApplicationResultDto<Guid>
                .Failure(ResultStatus.NotFound, 
                    ErrorResponseHelper.ToDictionary("ProductUpdate.Product.Null", "not fount product with this id."));
        }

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
                ResultStatus.ValidationError,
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
    
    public async Task<ApplicationResultDto<Guid>> UpdateImageAsync(ProductUpdateImageDto dto, CancellationToken ct)
    {
        var productResult = await GetById(dto.ProductId, ct);

        if (!productResult.IsSuccess)
            return ApplicationResultDto<Guid>.Failure(productResult.Status, productResult.Errors!);

        var product = productResult.Value!;

        await using var imageStream = dto.Image.OpenReadStream();

        string savedImagePath = await _imageStorageService.SaveAsync(imageStream,dto.Image.FileName,ct);
        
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
                    "Cannot delete this product because it is used in order snapshots."));
        }

        if (product.ImageUrl is not null)
            await _imageStorageService.DeleteAsync(product.ImageUrl, ct);

        _logger.LogInformation("product {ProductId} deleted", product.Id);

        return ApplicationResultDto<Guid>.Success(product.Id, ResultStatus.SuccessOk);
    }
    
    private ErrorList ValidateFilters(ProductFiltersDto filtersDto)
    {
        var errors = new ErrorList();
        
        if (filtersDto.MinPrice <= 0m)
            errors.Add(new Error("product_filters.min.invalid","min price can't be 0"));

        if (filtersDto.MaxPrice <= 0m)
            errors.Add(new Error("product_filters.mix.invalid","max price can't be 0"));
        
        if (filtersDto.MinPrice > filtersDto.MaxPrice)
            errors.Add(new Error("product_filters.conflict","min price can't be grater that max"));

        return errors;
    }

}