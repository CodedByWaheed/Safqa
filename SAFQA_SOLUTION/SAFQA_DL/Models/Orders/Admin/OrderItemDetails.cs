using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class OrderItemDetails
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string UnitName { get; set; } = "";
        public decimal RequestedQuantity { get; set; }
        public decimal? ConfirmedQuantity { get; set; }
        public decimal? UnitSellingPrice { get; set; }
        public byte ItemStatus { get; set; }
        public string? Notes { get; set; }
    }
}
