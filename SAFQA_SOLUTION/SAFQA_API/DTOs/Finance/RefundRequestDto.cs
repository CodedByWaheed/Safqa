using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class RefundRequestDto
    {
        [Range(1, int.MaxValue)]
        public int PaymentId { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }

        [Required, StringLength(500, MinimumLength = 1)]
        public string RefundReason { get; set; } = "";

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
