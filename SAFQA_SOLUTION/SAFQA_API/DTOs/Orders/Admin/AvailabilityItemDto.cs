using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class AvailabilityItemDto
    {
        [Range(1, int.MaxValue)]
        public int OrderItemId { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal AvailableQuantity { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
