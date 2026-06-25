using ECommercePlatform.Api.Auth;
using ECommercePlatform.Api.Mappings;
using ECommercePlatform.Api.Requests;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Services.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("{pageNumber:int}/{pageSize:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(int pageNumber, int pageSize, CancellationToken ct)
    {
        var products = await _productService.GetAll(pageNumber, pageSize, ct);
        
        return ApiResultMapper.ToActionResult(this,products);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetById(Guid id,CancellationToken ct)
    {
        var result = await _productService.GetById(id, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> Create([FromForm]ProductCreateRequest request, CancellationToken ct)
    {
        var productCreateDto = ProductRequestMapper.ToDto(request);
        
        var result = await _productService.Create(productCreateDto, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpPost("filtered")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetByFilters([FromBody]ProductFiltersDto request, CancellationToken ct)
    {
        var result = await _productService.GetAllByFilters(request, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpPost("name")]
    [Authorize(Policy = AppPolicy.ActiveUserPolicy)]
    public async Task<IActionResult> GetByName([FromBody]NameDto request, CancellationToken ct)
    {
        var result = await _productService.GetByName(request, ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpPatch]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> Update([FromBody]ProductUpdateDto request, CancellationToken ct)
    {
        var result = await _productService.UpdateAsync(request,ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpPatch("stocks")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> UpdateStocks([FromBody]ProductUpdateStocksDto request, CancellationToken ct)
    {
        var result = await _productService.UpdateStocksAsync(request,ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    
    }
    
    [HttpPatch("image")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> UpdateImage([FromForm]ProductImageUpdateRequest request, CancellationToken ct)
    {
        var productImageUpdateDto = ProductRequestMapper.ToDto(request);
        
        var result = await _productService.UpdateImageAsync(productImageUpdateDto,ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpDelete]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> Delete([FromBody] IdDto request, CancellationToken ct)
    {
        var result = await _productService.DeleteAsync(request,ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
    
    [HttpDelete("image")]
    [Authorize(Policy = AppPolicy.StaffPolicy)]
    public async Task<IActionResult> DeleteImage([FromBody] IdDto request, CancellationToken ct)
    {
        var result = await _productService.DeleteImageAsync(request,ct);
        
        return ApiResultMapper.ToActionResult(this, result);
    }
}