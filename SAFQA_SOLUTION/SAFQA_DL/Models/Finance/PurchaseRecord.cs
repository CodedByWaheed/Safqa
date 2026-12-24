using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Finance
{
    public class PurchaseRecord
    {
        public int PurchaseId { get; set; }

        public int OrderId { get; set; }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = "";

        public DateTime? PurchaseDate { get; set; }

        public byte Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<PurchaseItemRecord> Items { get; set; } = [];
    }
}
