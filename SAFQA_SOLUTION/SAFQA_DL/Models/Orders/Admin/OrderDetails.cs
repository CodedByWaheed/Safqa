using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class OrderDetails
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = "";
        public int UserId { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string? CustomerPhone { get; set; }
        public byte OrderStatus { get; set; }
        public string? CustomerNotes { get; set; }
        public string DeliveryCity { get; set; } = "";
        public string DeliveryArea { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public string? DeliveryNotes { get; set; }
        public int? RoundId { get; set; }
        public byte? RoundStatus { get; set; }
        public long? QuoteId { get; set; }
        public byte? QuoteStatus { get; set; }
        public decimal RequiredAdvanceAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<OrderItemDetails> Items { get; set; } = [];
        public InvoiceHeader? Invoice { get; set; }
    }
}
