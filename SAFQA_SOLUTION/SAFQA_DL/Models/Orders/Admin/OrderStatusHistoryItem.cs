using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class OrderStatusHistoryItem
    {
        public int HistoryId { get; set; }
        public int OrderId { get; set; }
        public byte? OldStatus { get; set; }
        public byte NewStatus { get; set; }
        public int ChangedByUserId { get; set; }
        public string ChangedByName { get; set; } = "";
        public DateTime ChangedAt { get; set; }
        public string? Notes { get; set; }
    }
}
