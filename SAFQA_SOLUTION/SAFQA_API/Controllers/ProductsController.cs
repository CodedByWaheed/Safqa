using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Product;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_BL.Models.Product;
using System.Security.Claims;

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
    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)?? User.FindFirstValue("sub");

        return int.TryParse(value, out var id) && id > 0? id: null;
    }

    // Public catalogue: active products only
    [AllowAnonymous]
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] int? categoryId,[FromQuery] string? search,[FromQuery] int page = 1,[FromQuery] int pageSize = 20)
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

    [Authorize(Roles ="2,3")]
    [HttpPost("admin/products")]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateRequest request,[FromServices] IAuthorizationService authorizationService)
    {
        int? actorId = GetCurrentUserId() ?? 0;

        var authresult = await authorizationService.AuthorizeAsync(User, actorId.Value, "Products");

        if (!authresult.Succeeded)
            return Forbid(); // 403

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

    [Authorize(Roles = "2,3")]
    [HttpPut("admin/products/{productId:int}")]
    public async Task<IActionResult> UpdateProduct(int productId,[FromBody] ProductUpdateRequest request,[FromServices] IAuthorizationService authorizationService)
    {
        int? actorId = GetCurrentUserId() ?? 0;

        var authresult = await authorizationService.AuthorizeAsync(User, actorId.Value, "Products");

        if (!authresult.Succeeded)
            return Forbid(); // 403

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

    
    [Authorize(Roles = "2,3")]
    [HttpPut("admin/products/{productId:int}/image")]
    public async Task<IActionResult> SetImage(int productId,[FromBody] UpdateProductImageRequest request, [FromServices] IAuthorizationService authorizationService)
    {
        int? actorId = GetCurrentUserId() ?? 0;

        var authresult = await authorizationService.AuthorizeAsync(User, actorId.Value, "Products");

        if (!authresult.Succeeded)
            return Forbid(); // 403

        await _productService.SetImageAsync(productId, request.ImageUrl);

        return Ok(new { imageUrl = request.ImageUrl });
    }

    [Authorize(Roles = "2,3")]
    [HttpDelete("admin/products/{productId:int}/image")]
    public async Task<IActionResult> DeleteImage(int productId, [FromServices] IAuthorizationService authorizationService)
    {
        int? actorId = GetCurrentUserId() ?? 0;

        var authresult = await authorizationService.AuthorizeAsync(User, actorId.Value, "Products");

        if (!authresult.Succeeded)
            return Forbid(); // 403

        await _productService.DeleteImageAsync(productId);

        return NoContent();
    }

    [Authorize(Roles = "2,3")]
    [HttpPut("admin/products/{productId:int}/status")]
    public async Task<IActionResult> SetStatus(
        int productId,
        [FromBody] ProductStatusRequest request,
        [FromServices] IAuthorizationService authorizationService)
    {
        int? actorId = GetCurrentUserId() ?? 0;

        var authresult = await authorizationService.AuthorizeAsync(User, actorId.Value, "Products");

        if (!authresult.Succeeded)
            return Forbid(); // 403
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