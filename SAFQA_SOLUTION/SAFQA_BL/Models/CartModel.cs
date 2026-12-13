namespace SAFQA_BL.Models.Cart;

public class CartModel
{
    public int CartId { get; set; }
    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int TotalItems { get; set; }

    public List<CartItemModel> Items { get; set; } = new();
}