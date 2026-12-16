using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Finance
{
    public class PaymentSummary
    {
        public int OrderId { get; set; }
        public decimal RequiredAdvanceAmount { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal VerifiedPayments { get; set; }
        public decimal QualifyingAdvancePayments { get; set; }
        public decimal CompletedRefunds { get; set; }
        public decimal NetPaid { get; set; }
        public decimal RemainingBalance { get; set; }
        public decimal OverpaymentAmount { get; set; }
    }
}
