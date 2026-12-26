using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Auth.PasswordChange;

public class PasswordChangeConfirmDto
{
    [Required]
    [RegularExpression(@"^\d{6}$")]
    public string Otp { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public string NewPassword { get; set; } = string.Empty;
}