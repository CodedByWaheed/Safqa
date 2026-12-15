using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class InvoiceItemDetails
    {
        public int InvoiceItemId { get; set; }
        public string ProductName { get; set; } = "";
        public string UnitName { get; set; } = "";
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
