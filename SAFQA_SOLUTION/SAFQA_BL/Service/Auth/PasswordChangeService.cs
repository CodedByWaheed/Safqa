using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SAFQA_BL.DTOs.Auth.PasswordChange;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Services.Auth.PasswordChange;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services.Auth;

public class PasswordChangeService : IPasswordChangeService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordChangeRepository _repository;
    private readonly IPasswordHasher<UserDataModel> _passwordHasher;
    private readonly OtpSecurityService _otpSecurity;
    private readonly IEmailSender _emailSender;
    private readonly ISmsSender _smsSender;
    private readonly IConfiguration _configuration;

    public PasswordChangeService(
        IUserRepository userRepository,
        IPasswordChangeRepository repository,
        IPasswordHasher<UserDataModel> passwordHasher,
        OtpSecurityService otpSecurity,
        IEmailSender emailSender,
        ISmsSender smsSender,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _repository = repository;
        _passwordHasher = passwordHasher;
        _otpSecurity = otpSecurity;
        _emailSender = emailSender;
        _smsSender = smsSender;
        _configuration = configuration;
    }

    public Task<PasswordChangeChannelModel?> GetChannelsAsync(int userId)
    {
        return _repository.GetChannelsAsync(userId);
    }

    public async Task<PasswordChangeResultModel> RequestOtpAsync(int userId,string channel,string currentPassword,string ipAddress)
    {
        var lockRemaining =
            await _repository.GetPasswordLockRemainingSecondsAsync(userId);

        if (lockRemaining > 0)
        {
            return new PasswordChangeResultModel
            {
                Code = "Locked",
                RetryAfter = lockRemaining
            };
        }

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
            return new PasswordChangeResultModel
            {
                Code = "Unavailable"
            };

        var verification = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            currentPassword);

        if (verification == PasswordVerificationResult.Failed)
        {
            return await _repository.RecordPasswordFailureAsync(
                userId,
                ipAddress);
        }

        // Correct current password: reset its failure counter.
        await _repository.ResetPasswordFailuresAsync(userId);

        var channels = await _repository.GetChannelsAsync(userId);

        if (channels == null)
            return new PasswordChangeResultModel
            {
                Code = "Unavailable"
            };

        string destination;

        if (channel == "Email" &&
            channels.EmailVerified &&
            !string.IsNullOrWhiteSpace(channels.Email))
        {
            destination = channels.Email;
        }
        else if (channel == "Sms" &&
                 channels.PhoneVerified &&
                 !string.IsNullOrWhiteSpace(channels.Phone))
        {
            destination = channels.Phone;
        }
        else
        {
            return new PasswordChangeResultModel
            {
                Code = "Unavailable"
            };
        }

        var otp = _otpSecurity.GenerateOtp();
        var otpHash = _otpSecurity.ComputeHash(userId, otp);

        var reservation = await _repository.ReserveOtpAsync(
            new PasswordChangeOtpReservationModel
            {
                UserId = userId,
                Channel = channel,
                IPAddress = ipAddress,
                OtpHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            });

        if (!reservation.Success)
            return reservation;

        try
        {
            if (channel == "Email")
            {
                await _emailSender.SendAsync(
                   destination,
                   "SAFQA Password Change",
                    OtpDelivery.EmailBody("SAFQA Password Change", otp)
                      );
                //await _emailSender.SendAsync(
                //    destination,
                //    "SAFQA Password Change",
                //     $@"
                //     <!DOCTYPE html>
                //      <html>
                //      <head><meta name='viewport' content='width=device-width,initial-scale=1'></head>
                //      <body style='margin:0;padding:20px 10px;background:#f4f4f4;font-family:Arial,sans-serif;'>
                //      <div style='max-width:450px;margin:auto;padding:25px 15px;background:#fff;border-radius:12px;text-align:center;box-sizing:border-box;'>
                //      <h2 style='color:#1c1c1c;'>SAFQA Password Change</h2>
                //      <p style='font-size:16px;color:#555;'>Your verification code is:</p>
                //      <div style='margin:25px 0;'>{string.Join("", otp.ToString().Select(d => $@"<span style='display:inline-block;width:38px;max-width:10vw;height:50px;line-height:50px;margin:3px;border:1px solid #d9b84c;border-radius:8px;background:#f9f9f9;color:#1c1c1c;font-size:24px;font-weight:bold;'>{d}</span>"))}</div>
                //      <p style='font-size:13px;color:#888;'>Do not share this code with anyone.</p>
                //      <p style='font-size:12px;color:#aaa;margin-top:25px;'>SAFQA - Secure Account Verification</p>
                //      </div>
                //      </body>
                //      </html>"
                //       );
            }
            else
            {
                await _smsSender.SendAsync(
                    destination,
                    $"SAFQA verification code: {otp}.");
            }

            return new PasswordChangeResultModel
            {
                Success = true,
                Code = "OtpSent"
            };
        }
        catch
        {
            await _repository.InvalidateOtpAsync(userId);

            return new PasswordChangeResultModel
            {
                Code = "DeliveryFailed"
            };
        }
    }

    public async Task<PasswordChangeResultModel> ConfirmAsync(
    int userId,
    string otp,
    string newPassword,
    string ipAddress)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            return new PasswordChangeResultModel
            {
                Code = "Unavailable"
            };
        }

        var currentVerification =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                newPassword);

        if (currentVerification != PasswordVerificationResult.Failed)
        {
            return new PasswordChangeResultModel
            {
                Code = "SamePassword"
            };
        }

        // ضع فحص الكلمات الشائعة أو المسربة هنا قبل HashPassword.
        var newPasswordHash = _passwordHasher.HashPassword(user, newPassword);

        var candidateOtpHash =
            _otpSecurity.ComputeHash(userId, otp);

        return await _repository.CompleteAsync(
            userId,
            candidateOtpHash,
            newPasswordHash,
            ipAddress);
    }
}