using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class PurchaseItemDto
    {
        [Range(1, int.MaxValue)]
        public int OrderItemId { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal UnitCost { get; set; }
    }
}
