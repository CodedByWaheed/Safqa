namespace SAFQA_API.DTOs.Orders;

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte OrderStatus { get; set; }

    public string? CustomerNotes { get; set; }

    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryArea { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }

    public decimal RequiredAdvanceAmount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<OrderItemResponseDto> Items { get; set; } = [];
}