using System.ComponentModel.DataAnnotations;

namespace SAFQA_API.DTOs.Auth
{
    public class VerificationRequestDto
    {
        [Required, RegularExpression("^(Email|Sms)$")] public string Channel { get; set; } = "";
    }

    public class VerificationConfirmDto : VerificationRequestDto
    {
        [Required, RegularExpression("^[0-9]{6}$")] public string Otp { get; set; } = "";
    }
}
