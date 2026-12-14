namespace SAFQA_DL.Models;

public class OrderItemModel
{
    public int OrderItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public decimal RequestedQuantity { get; set; }
    public decimal? ConfirmedQuantity { get; set; }
    public byte ItemStatus { get; set; }
}