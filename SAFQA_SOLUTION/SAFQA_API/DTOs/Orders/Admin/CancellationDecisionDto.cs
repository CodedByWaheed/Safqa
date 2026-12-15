using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class CancellationDecisionDto
    {
        public bool Approved { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 1)]
        public string Reason { get; set; } = "";
    }
}
