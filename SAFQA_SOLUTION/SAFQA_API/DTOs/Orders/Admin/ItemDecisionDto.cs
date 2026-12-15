using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class ItemDecisionDto
    {
        [Range(1, int.MaxValue)]
        public int OrderItemId { get; set; }

        [Required]
        [RegularExpression("^(Confirmed|Cancelled)$")]
        public string Decision { get; set; } = "";
    }
}
