namespace SAFQA_DL.Models;

public class PasswordChangeChannelModel
{
    public string? Email { get; set; }
    public string? Phone { get; set; }

    public bool EmailVerified { get; set; }
    public bool PhoneVerified { get; set; }
}