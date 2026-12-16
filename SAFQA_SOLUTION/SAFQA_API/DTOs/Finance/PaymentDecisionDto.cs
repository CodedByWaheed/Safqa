using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class PaymentDecisionDto
    {
        public bool Approved { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }
    }
}
