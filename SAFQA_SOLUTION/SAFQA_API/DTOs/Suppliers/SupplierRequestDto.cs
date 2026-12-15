using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Suppliers;

public class SupplierRequestDto
{
    [Required]
    [MaxLength(150)]
    public string SupplierName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<SupplierContactRequestDto> Contacts { get; set; } = [];
}