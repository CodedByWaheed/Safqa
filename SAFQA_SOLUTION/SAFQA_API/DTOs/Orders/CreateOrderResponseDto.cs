namespace SAFQA_API.DTOs.Orders;

public class CreateOrderResponseDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte OrderStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}