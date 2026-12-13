namespace SAFQA_BL.DTOs.Product;

public class ProductResponseDto
{
    public int ProductId { get; set; }
    public int CategoryId { get; set; }
    public int UnitId { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public decimal MinimumQuantity { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public string? UnitName { get; set; }
    public string? UnitSymbol { get; set; }
}