namespace SAFQA_DL.Models;

public class DeliveryModel
{
    public int DeliveryId { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }

    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryArea { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? DeliveryNotes { get; set; }

    public string? CourierName { get; set; }
    public string? CourierPhone { get; set; }

    public decimal DeliveryFee { get; set; }
    public byte DeliveryStatus { get; set; }
    public string? DeliveryStatusName { get; set; }

    public DateTime? DeliveredAt { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public int TotalCount { get; set; }
}