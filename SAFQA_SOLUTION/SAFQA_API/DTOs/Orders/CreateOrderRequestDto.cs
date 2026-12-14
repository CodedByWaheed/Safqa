using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders;

public class CreateOrderRequestDto
{
    [StringLength(500)]
    public string? CustomerNotes { get; set; }
}