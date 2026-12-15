using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Models.Orders.Admin
{
    public class ItemDecisionRequest
    {
        public int OrderItemId { get; set; }

        // Confirmed or Cancelled
        public string Decision { get; set; } = "";
    }
}
