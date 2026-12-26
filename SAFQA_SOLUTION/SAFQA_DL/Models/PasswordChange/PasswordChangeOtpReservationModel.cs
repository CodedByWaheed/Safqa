namespace SAFQA_DL.Models;

public class PasswordChangeOtpReservationModel
{
    public int UserId { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string IPAddress { get; set; } = string.Empty;

    public byte[] OtpHash { get; set; } = [];

    public DateTime ExpiresAt { get; set; }
}