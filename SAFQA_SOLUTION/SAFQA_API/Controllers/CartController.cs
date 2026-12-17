using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Cart;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Cart;
using System.Security.Claims;
 
namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize] 
//[Authorize(Policy = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();

        var cart = await _cartService.GetCartAsync(userId);

        return Ok(Map(cart));
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemRequest request)
    {
        var userId = GetUserId();

        var wasCreated = await _cartService.AddItemAsync(
            userId,
            request.ProductId,
            request.Quantity);

        var response = new
        {
            productId = request.ProductId,
            quantityAdded = request.Quantity
        };

        return wasCreated
            ? StatusCode(StatusCodes.Status201Created, response)
            : Ok(response);
    }

    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> UpdateItemQuantity(
        int productId,
        [FromBody] UpdateCartItemRequest request)
    {
        var userId = GetUserId();

        await _cartService.UpdateItemQuantityAsync(
            userId,
            productId,
            request.Quantity);

        return NoContent();
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var userId = GetUserId();

        await _cartService.RemoveItemAsync(userId, productId);

        return NoContent();
    }

    [HttpDelete("items")]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetUserId();

        await _cartService.ClearAsync(userId);

        return NoContent();
    }

    private int GetUserId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(userIdValue, out var userId))
            throw new UnauthorizedAccessException(
                "Authenticated user ID is missing or invalid.");

        return userId;
    }

    private static CartResponseDto Map(CartModel cart)
    {
        return new CartResponseDto
        {
            CartId = cart.CartId,
            TotalItems = cart.TotalItems,

            Items = cart.Items.Select(item => new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                ImageUrl = item.ImageUrl,
                Quantity = item.Quantity,
                MinimumQuantity = item.MinimumQuantity,
                MinPrice = item.MinPrice,
                MaxPrice = item.MaxPrice,
                UnitId = item.UnitId,
                UnitName = item.UnitName,
                UnitSymbol = item.UnitSymbol,
                IsActive = item.IsActive
            }).ToList()
        };
    }
}