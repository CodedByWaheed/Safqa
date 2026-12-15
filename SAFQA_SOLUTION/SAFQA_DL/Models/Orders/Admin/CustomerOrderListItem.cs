using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class CustomerOrderListItem
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = "";
        public byte OrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string DeliveryCity { get; set; } = "";
        public string DeliveryArea { get; set; } = "";
        public decimal RequiredAdvanceAmount { get; set; }
        public string? InvoiceNumber { get; set; }
        public decimal? TotalAmount { get; set; }
        public int TotalCount { get; set; }
    }
}
