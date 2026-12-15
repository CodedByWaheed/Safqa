using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Models.Orders.Admin
{
    public class PricingItemRequest
    {
        public int OrderItemId { get; set; }
        public decimal UnitSellingPrice { get; set; }
    }
}
