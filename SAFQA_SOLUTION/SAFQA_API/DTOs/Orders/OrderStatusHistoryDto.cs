namespace SAFQA_API.DTOs.Orders;

public class OrderStatusHistoryDto
{
    public byte? OldStatus { get; set; }
    public byte NewStatus { get; set; }
    public DateTime ChangedAt { get; set; }
}