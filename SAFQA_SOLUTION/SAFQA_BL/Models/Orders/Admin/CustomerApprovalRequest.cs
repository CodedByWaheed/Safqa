using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Models.Orders.Admin
{
    public class CustomerApprovalRequest
    {
        public bool Approved { get; set; }
        public string? Notes { get; set; }
    }
}
