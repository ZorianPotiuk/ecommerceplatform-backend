using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Products;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var products = await _productService.Get(ct);
        
        return ApiResultMapper.ToActionResult(this,products);
    }

    [HttpGet("{id:guid}")]

    public async Task<IActionResult> GetById([FromRoute]Guid id,CancellationToken ct)
    {
        var result = await _productService.GetById(id, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto productRequest, CancellationToken ct)
    {
        var result = await _productService.Create(productRequest, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
}