using System.ComponentModel.DataAnnotations;
namespace SAFQA_BL.DTOs.Auth.PasswordRecovery;

public class RecoveryRequestOtpDto
{
    [Required, EmailAddress, MaxLength(254)] 
    public string Email { get; set; } = "";

    [Required, RegularExpression("^(Email|Sms)$")]
    public string Channel { get; set; } = "";
}

public class RecoveryConfirmDto
{
    [Required, EmailAddress, MaxLength(254)] 
    public string Email { get; set; } = "";
    [Required, RegularExpression("^[0-9]{6}$")] 
    public string Otp { get; set; } = "";
    [Required, MinLength(8), MaxLength(128)] 
    public string NewPassword { get; set; } = "";
}