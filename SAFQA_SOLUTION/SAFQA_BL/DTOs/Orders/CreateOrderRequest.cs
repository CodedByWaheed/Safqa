using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Orders;

public class CreateOrderRequest
{
    [MaxLength(500)]
    public string? CustomerNotes { get; set; }
    
}