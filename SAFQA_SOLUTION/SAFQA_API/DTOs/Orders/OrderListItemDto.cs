namespace SAFQA_API.DTOs.Orders;

public class OrderListItemDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte OrderStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ItemsCount { get; set; }
}