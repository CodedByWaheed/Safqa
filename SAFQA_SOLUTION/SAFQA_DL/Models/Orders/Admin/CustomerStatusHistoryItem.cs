using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class CustomerStatusHistoryItem
    {
        public byte? OldStatus { get; set; }
        public byte NewStatus { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
