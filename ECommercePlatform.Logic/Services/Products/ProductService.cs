using ECommercePlatform.Core.Enums;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Models;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using ECommercePlatform.Logic.Factories;
using ECommercePlatform.Logic.Helper;
using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Logic.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<ApplicationResultDto<List<Product>>> Get(CancellationToken ct)
    {
        var products = await _productRepository.GetAllAsync(ct);
        
        _logger.LogInformation("get all products");
        return products.Count == 0 ?
            ApplicationResultDto<List<Product>>.SuccessNoContent() :
            ApplicationResultDto<List<Product>>.Success(products,ResultStatus.SuccessOk);
    }

    public async Task<ApplicationResultDto<Guid>> Create(ProductDto productRequest, CancellationToken ct)
    {
        var productResult = ProductFactory.Create(productRequest , Category.uncategoriz_product);

        if (productResult.IsFailure)
            return ApplicationResultDto<Guid>.Failure(ResultStatus.ValidationError,
                ErrorResponseHelper.ToDictionary(productResult.Error));
        
        await _productRepository.CreateAsync(productResult.Value,ct);
        
        return ApplicationResultDto<Guid>.Success(productResult.Value.Id, ResultStatus.SuccessCreated);
    }

    public async Task<ApplicationResultDto<Product>> GetById(Guid id, CancellationToken ct)
    {
       var product = await _productRepository.GetByIdAsync(id,ct);

       return product is null ? 
           ApplicationResultDto<Product>.FailureNoContent(ResultStatus.NotFound) : 
           ApplicationResultDto<Product>.Success(product,ResultStatus.SuccessOk);
    }

}