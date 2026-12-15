using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Models.Orders.Admin
{
    public class PricingRequest
    {
        public List<PricingItemRequest> Items { get; set; } = [];
        public decimal DeliveryFee { get; set; }
        public decimal RequiredAdvanceAmount { get; set; }
    }
}
