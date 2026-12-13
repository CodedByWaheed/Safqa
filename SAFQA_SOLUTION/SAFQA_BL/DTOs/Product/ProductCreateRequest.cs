using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Product;


public class ProductCreateRequest
{
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int UnitId { get; set; }

    [Required, MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Url]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999")]
    public decimal MinimumQuantity { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal? MaxPrice { get; set; }
}