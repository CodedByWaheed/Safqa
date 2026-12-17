using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Cart;
using SAFQA_DL.Interfaces;
using Microsoft.Data.SqlClient;


namespace SAFQA_BL.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartModel> GetCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);

        return new CartModel
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            TotalItems = cart.Items.Count,

            Items = cart.Items.Select(item => new CartItemModel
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

    public Task<bool> AddItemAsync(int userId,int productId,decimal quantity)
    {
        try
        {
            return _cartRepository.AddItemAsync(userId, productId, quantity);
        }
        catch (SqlException ex){
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
        
    }

    public Task UpdateItemQuantityAsync(int userId,int productId,decimal quantity)
    {
        try
        {
        return _cartRepository.UpdateItemQuantityAsync(userId, productId, quantity);
        }
        catch (SqlException ex){
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task RemoveItemAsync(int userId, int productId)
    {
        try
        {
        return _cartRepository.RemoveItemAsync(userId, productId);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task ClearAsync(int userId)
    {
        try
        {
        return _cartRepository.ClearAsync(userId);

        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }
}