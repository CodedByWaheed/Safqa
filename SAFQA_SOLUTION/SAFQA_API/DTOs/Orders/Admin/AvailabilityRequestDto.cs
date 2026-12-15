using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class AvailabilityRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<AvailabilityItemDto> Items { get; set; } = [];
    }
}
