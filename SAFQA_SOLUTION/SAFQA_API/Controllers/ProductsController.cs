using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Product;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_BL.Models.Product;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/Products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    //private readonly IProductImageStorage _imageStorage;

    public ProductsController(
        IProductService productService /*,IProductImageStorage imageStorage*/)
    {
        _productService = productService;
        //_imageStorage = imageStorage;
    }

    // Public catalogue: active products only
    [AllowAnonymous]
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] int? categoryId,[FromQuery] string? search,
        [FromQuery] int page = 1,[FromQuery] int pageSize = 20)
    {
        var result = await _productService.GetActivePagedAsync(categoryId, search, page, pageSize);

        return Ok(new PagedResponseDto<ProductResponseDto>
        {
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Items = result.Items.Select(Map).ToList()
        });
    }

    [AllowAnonymous]
    [HttpGet("products/{productId:int}")]
    public async Task<IActionResult> GetProduct(int productId)
    {
        var product = await _productService.GetActiveByIdAsync(productId);

        if (product is null)
            return NotFound();

        return Ok(Map(product));
    }

    //[Authorize(Policy = "ManageProducts")]
    [HttpPost("admin/products")]
    public async Task<IActionResult> CreateProduct(
        [FromBody] ProductCreateRequest request)
    {
        var id = await _productService.CreateAsync(new ProductCreateModel
        {
            CategoryId = request.CategoryId,
            UnitId = request.UnitId,
            ProductName = request.ProductName,
            Description = request.Description,
            URL = request.ImageUrl,
            MinimumQuantity = request.MinimumQuantity,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice
        });

        return CreatedAtAction(nameof(GetProduct),new { productId = id },new { productId = id });
    }

    //[Authorize(Policy = "ManageProducts")]
    [HttpPut("admin/products/{productId:int}")]
    public async Task<IActionResult> UpdateProduct(
        int productId,
        [FromBody] ProductUpdateRequest request)
    {
        await _productService.UpdateAsync(new ProductUpdateModel
        {
            ProductId = productId,
            CategoryId = request.CategoryId,
            UnitId = request.UnitId,
            ProductName = request.ProductName,
            Description = request.Description,
            URL = request.ImageUrl,
            MinimumQuantity = request.MinimumQuantity,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice
        });

        return NoContent();
    }

    
    //[Authorize(Policy = "ManageProducts")]
    [HttpPut("admin/products/{productId:int}/image")]
    public async Task<IActionResult> SetImage(int productId,[FromBody] UpdateProductImageRequest request)
    {
        await _productService.SetImageAsync(productId, request.ImageUrl);

        return Ok(new { imageUrl = request.ImageUrl });
    }

    //[Authorize(Policy = "ManageProducts")]
    [HttpDelete("admin/products/{productId:int}/image")]
    public async Task<IActionResult> DeleteImage(int productId)
    {
        await _productService.DeleteImageAsync(productId);

        return NoContent();
    }

    //[Authorize(Policy = "ManageProducts")]
    [HttpPut("admin/products/{productId:int}/status")]
    public async Task<IActionResult> SetStatus(
        int productId,
        [FromBody] ProductStatusRequest request)
    {
        await _productService.SetStatusAsync(productId, request.IsActive);
        return NoContent();
    }

    private static ProductResponseDto Map(ProductModel p) => new()
    {
        ProductId = p.ProductId,
        CategoryId = p.CategoryId,
        UnitId = p.UnitId,
        ProductName = p.ProductName,
        Description = p.Description,
        ImageUrl = p.ImageUrl,
        MinimumQuantity = p.MinimumQuantity,
        MinPrice = p.MinPrice,
        MaxPrice = p.MaxPrice,
        UnitName = p.UnitName,
        UnitSymbol = p.UnitSymbol
    };
}