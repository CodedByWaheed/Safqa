using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Deliveries;

public class SetDeliveryStatusRequestDto
{
    [Range(3, 6)]
    public byte DeliveryStatus { get; set; } = 3;

    [MaxLength(500)]
    public string? Notes { get; set; }
}