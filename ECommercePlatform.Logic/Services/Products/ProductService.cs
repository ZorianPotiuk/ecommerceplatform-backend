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
           ApplicationResultDto<Product>.FailureNoContent(ResultStatus.NotFound) : 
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