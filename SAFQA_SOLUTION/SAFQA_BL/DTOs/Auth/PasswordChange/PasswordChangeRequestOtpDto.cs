using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Auth.PasswordChange;

public class PasswordChangeRequestOtpDto
{
    [Required]
    [RegularExpression("^(Email|Sms)$")]
    public string Channel { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string CurrentPassword { get; set; } = string.Empty;
}