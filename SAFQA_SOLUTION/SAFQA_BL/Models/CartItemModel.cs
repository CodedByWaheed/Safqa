namespace SAFQA_BL.Models.Cart;

public class CartItemModel
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public decimal Quantity { get; set; }
    public decimal MinimumQuantity { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}