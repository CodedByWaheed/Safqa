using SAFQA_BL.enums;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Services.Auth.PasswordChange;
using SAFQA_DL.Interfaces;

namespace SAFQA_BL.Services.Auth;



public sealed class ContactVerificationService(IContactVerificationRepository repository, OtpSecurityService otp,IEmailSender email, ISmsSender sms) : IContactVerificationService
{
    public async Task<string> RequestAsync(int userId, string channel, string ip, CancellationToken ct)
    {
        var code = otp.GenerateOtp();
        var (status, to) = await repository.IssueAsync(userId, channel, Hash(userId, channel, code), ip);
        if (status != "Sent") return status;

        if (channel == "Email")
            await email.SendAsync(to!, "SAFQA Verification",
                OtpDelivery.EmailBody("SAFQA Verification", code), ct);
        else
            await sms.SendAsync(to!, $"SAFQA verification code: {code}.", ct);

        return status;
    }

    public Task<bool> ConfirmAsync(int userId, string channel, string code, string ip) =>
        repository.ConfirmAsync(userId, channel, Hash(userId, channel, code), ip);

    private byte[] Hash(int userId, string channel, string code) => otp.ComputeHash(
        channel == "Email" ? OtpPurpose.EmailVerification : OtpPurpose.PhoneVerification, userId, code);
}