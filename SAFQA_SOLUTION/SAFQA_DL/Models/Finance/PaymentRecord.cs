using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Finance
{
    public class PaymentRecord
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public byte PaymentType { get; set; }
        public byte PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public byte PaymentStatus { get; set; }
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public int? VerifiedByUserId { get; set; }
        public int? RecordedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
