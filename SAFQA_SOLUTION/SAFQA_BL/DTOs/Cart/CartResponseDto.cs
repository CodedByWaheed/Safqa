namespace SAFQA_BL.DTOs.Cart;

public class CartResponseDto
{
    public int CartId { get; set; }
    public int TotalItems { get; set; }

    public List<CartItemResponseDto> Items { get; set; } = new();
}