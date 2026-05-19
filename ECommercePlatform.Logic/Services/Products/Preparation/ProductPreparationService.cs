using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Products;

public class ProductPreparationService : IProductPreparationService
{
    private readonly IProductImageStorageService _imageStorageService;
    private readonly ILogger<ProductPreparationService> _logger;

    public ProductPreparationService(
        IProductImageStorageService imageStorageService,
        ILogger<ProductPreparationService> logger)
    {
        _imageStorageService = imageStorageService;
        _logger = logger;
    }

    public async Task<ApplicationResultDto<Product>> PrepareToAdd(ProductCreateDto productCreateDto,
        Category productCategory, CancellationToken ct)
    {
        var productResult = ProductFactory.Create(productCreateDto, productCategory);

        if (productResult.IsFailure)
        {
            _logger.LogWarning("product isn't create by validation problem");
            
            return ApplicationResultDto<Product>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(productResult.Error));
        }

        var product = productResult.Value;

        if (productCreateDto.ImageStream is null || string.IsNullOrWhiteSpace(productCreateDto.ImageFileName))
            return ApplicationResultDto<Product>.Success(product, ResultStatus.SuccessOk);

        await using var imageStream = productCreateDto.ImageStream;

        var savedImagePath = await _imageStorageService.SaveAsync(
            imageStream, productCreateDto.ImageFileName, ct);

        _logger.LogInformation("product image saved for product {ProductId} at {ImagePath}",
            product.Id, savedImagePath);
 
        if (!product.AddImageUrl(savedImagePath))
        {
            await _imageStorageService.DeleteAsync(savedImagePath, ct);

            _logger.LogError("failed to attach image path {ImagePath} to product {ProductId}",
                savedImagePath,product.Id);

            return ApplicationResultDto<Product>.Failure(
                ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary("product_image", "failed to attach image to product"));
        }

        return ApplicationResultDto<Product>.Success(product, ResultStatus.SuccessOk);
    }
}