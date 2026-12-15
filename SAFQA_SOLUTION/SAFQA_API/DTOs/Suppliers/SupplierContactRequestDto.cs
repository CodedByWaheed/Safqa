using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Suppliers;

public class SupplierContactRequestDto
{
    [MaxLength(100)]
    public string? ContactName { get; set; }

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    [MaxLength(300)]
    public string? Notes { get; set; }
}