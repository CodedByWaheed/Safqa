using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class RefundDecisionDto
    {
        public bool Approved { get; set; }

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
