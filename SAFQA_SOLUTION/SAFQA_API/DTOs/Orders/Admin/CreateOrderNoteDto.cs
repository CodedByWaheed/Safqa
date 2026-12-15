using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class CreateOrderNoteDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Note { get; set; } = "";
    }
}
