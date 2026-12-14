namespace SAFQA_BL.DTOs.Orders;

public class OrderItemResponse
{
    public int OrderItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public decimal RequestedQuantity { get; set; }
    public decimal? UnitSellingPrice { get; set; }
    public decimal? ConfirmedQuantity { get; set; }
    public byte ItemStatus { get; set; }
}