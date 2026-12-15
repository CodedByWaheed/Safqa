using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models.Orders.Admin
{
    public class OrderNoteDetails
    {
        public int OrderNoteId { get; set; }
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string AdminName { get; set; } = "";
        public string Note { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int TotalCount { get; set; }
    }
}
