using SAFQA_BL.Models.Cart;

namespace SAFQA_BL.Interface;

public interface ICartService
{
    Task<CartModel> GetCartAsync(int userId);

    Task<bool> AddItemAsync(
        int userId,
        int productId,
        decimal quantity);

    Task UpdateItemQuantityAsync(
        int userId,
        int productId,
        decimal quantity);

    Task RemoveItemAsync(int userId, int productId);

    Task ClearAsync(int userId);
}