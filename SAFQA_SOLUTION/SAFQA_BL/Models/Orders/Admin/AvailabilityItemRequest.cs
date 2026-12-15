using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Models.Orders.Admin
{
    public class AvailabilityItemRequest
    {
        public int OrderItemId { get; set; }
        public decimal AvailableQuantity { get; set; }
        public string? Notes { get; set; }
    }
}
