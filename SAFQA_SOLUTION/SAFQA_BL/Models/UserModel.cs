namespace SAFQA_BL.Models
{
    public class UserModel
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public long PermissionMask { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}