using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Suppliers;

public class SupplierAccountCreateDto
{
    // User
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    // Supplier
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