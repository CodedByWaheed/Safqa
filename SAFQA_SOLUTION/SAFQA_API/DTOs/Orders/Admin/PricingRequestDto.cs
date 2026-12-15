using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class PricingRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<PricingItemDto> Items { get; set; } = [];

        [Range(typeof(decimal), "0", "9999999999")]
        public decimal DeliveryFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal RequiredAdvanceAmount { get; set; }
    }
}
