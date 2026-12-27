using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class AdminOrderListItem
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = "";
        public int UserId { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string? CustomerPhone { get; set; }
        public byte OrderStatus { get; set; }
        public decimal RequiredAdvanceAmount { get; set; }
        public int? RoundId { get; set; }
        public byte? RoundStatus { get; set; }
        public long? QuoteId { get; set; }
        public byte? QuoteStatus { get; set; }
        public decimal DeliveryFee { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int TotalCount { get; set; }
    }
}
