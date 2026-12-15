using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class InvoiceDetails
    {
        public InvoiceHeader Header { get; set; } = new();
        public List<InvoiceItemDetails> Items { get; set; } = [];
    }
}
