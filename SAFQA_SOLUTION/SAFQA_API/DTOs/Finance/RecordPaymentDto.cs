using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Finance
{
    public class RecordPaymentDto
    {
        [Range(1, 4)]
        public byte PaymentType { get; set; }

        [Range(1, 3)]
        public byte PaymentMethod { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}
