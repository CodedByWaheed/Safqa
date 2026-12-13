namespace SAFQA_DL.Models.Cart;

public class CartModel
{
    public int CartId { get; set; }
    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<CartItemModel> Items { get; set; } = new();

    // Number of distinct products, not sum of quantities.
    public int TotalItems => Items.Count;
}