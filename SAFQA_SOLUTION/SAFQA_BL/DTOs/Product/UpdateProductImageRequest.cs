using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Product;

public class UpdateProductImageRequest
{
    [Required]
    [Url]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;
}