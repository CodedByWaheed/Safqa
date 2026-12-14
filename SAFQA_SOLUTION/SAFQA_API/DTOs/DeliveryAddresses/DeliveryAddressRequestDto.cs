using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.DeliveryAddresses;

public class DeliveryAddressRequestDto
{
    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Area { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string DetailedAddress { get; set; } = string.Empty;

    [StringLength(500)]
    public string? AddressNotes { get; set; }
}