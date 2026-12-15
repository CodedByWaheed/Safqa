using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Orders.Admin
{
    public class CustomerApprovalDto
    {
        public bool Approved { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
