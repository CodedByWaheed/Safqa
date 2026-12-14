namespace SAFQA_BL.DTOs.Orders;

public class OrderCreatedResponse
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte OrderStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}