namespace SAFQA_BL.Models.Auth
{
    public class RefreshTokenResult
    {
        public int UserId { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}