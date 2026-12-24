using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Finance
{
    public class PurchaseItemRecord
    {
        public int PurchaseItemId { get; set; }

        public int OrderItemId { get; set; }

        public string ProductName { get; set; } = "";

        public string UnitName { get; set; } = "";

        public decimal Quantity { get; set; }

        public decimal UnitCost { get; set; }

        public decimal LineCost { get; set; }

        public long? BidItemId { get; set; }

        public int AttemptNumber { get; set; }

        public string? QualityNotes { get; set; }
    }
}
