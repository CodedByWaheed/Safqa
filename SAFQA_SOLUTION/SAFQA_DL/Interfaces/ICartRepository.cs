using SAFQA_DL.Models.Cart;

namespace SAFQA_DL.Interfaces;

public interface ICartRepository
{
    Task<CartModel> GetByUserIdAsync(int userId);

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