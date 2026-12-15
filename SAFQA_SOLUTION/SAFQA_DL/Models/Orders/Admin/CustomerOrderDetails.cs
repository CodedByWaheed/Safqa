using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class CustomerOrderDetails
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = "";
        public byte OrderStatus { get; set; }
        public string? CustomerNotes { get; set; }
        public string DeliveryCity { get; set; } = "";
        public string DeliveryArea { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public string? DeliveryNotes { get; set; }
        public decimal RequiredAdvanceAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<CustomerOrderItem> Items { get; set; } = [];
        public List<CustomerStatusHistoryItem> StatusHistory { get; set; } = [];
    }
}
