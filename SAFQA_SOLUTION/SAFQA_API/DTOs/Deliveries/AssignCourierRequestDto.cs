using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Deliveries;

public class AssignCourierRequestDto
{
    [Required]
    [MaxLength(150)]
    public string CourierName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string CourierPhone { get; set; } = string.Empty;
}