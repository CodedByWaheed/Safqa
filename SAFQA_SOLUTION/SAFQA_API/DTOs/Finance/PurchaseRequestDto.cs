using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class PurchaseRequestDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required, MinLength(1)]
        public List<PurchaseItemDto> Items { get; set; } = [];
    }
}
