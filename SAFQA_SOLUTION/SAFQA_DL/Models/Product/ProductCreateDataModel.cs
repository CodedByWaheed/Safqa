namespace SAFQA_DL.Models;

public class ProductCreateDataModel
{
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? URL { get; set; }
    public decimal MinimumQuantity { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}