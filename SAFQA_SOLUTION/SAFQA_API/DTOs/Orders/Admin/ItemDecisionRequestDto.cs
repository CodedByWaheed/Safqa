using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class ItemDecisionRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<ItemDecisionDto> Items { get; set; } = [];
    }
}
