using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Models
{
    public class RefreshTokenModel
    {
        public long RefreshTokenId { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public long? ReplacedByTokenId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
