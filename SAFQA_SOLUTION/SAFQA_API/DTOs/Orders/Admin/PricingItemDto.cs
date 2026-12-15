using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class PricingItemDto
    {
        [Range(1, int.MaxValue)]
        public int OrderItemId { get; set; }

        [Range(typeof(decimal), "0", "9999999999")]
        public decimal UnitSellingPrice { get; set; }
    }
}
