using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Finance
{
    public class RefundRecord
    {
        public int RefundId { get; set; }
        public int OrderId { get; set; }
        public int? PaymentId { get; set; }
        public byte? PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string RefundReason { get; set; } = "";
        public byte RefundStatus { get; set; }
        public string? TransactionReference { get; set; }
        public string? RejectionReason { get; set; }
        public int? ProcessedByUserId { get; set; }
        public string? ProcessedByName { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
