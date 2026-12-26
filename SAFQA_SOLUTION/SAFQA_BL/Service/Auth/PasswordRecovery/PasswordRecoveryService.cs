using Microsoft.AspNetCore.Identity;
using SAFQA_BL.enums;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Services.Auth.PasswordChange;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services.Auth.PasswordRecovery;

public sealed class PasswordRecoveryService : IPasswordRecoveryService
{
    private readonly IUserRepository _users;
    private readonly IPasswordRecoveryRepository _repository;
    private readonly IPasswordHasher<UserDataModel> _hasher;
    private readonly IPasswordPolicy _policy;
    private readonly OtpSecurityService _otp;

    public PasswordRecoveryService(IUserRepository users, IPasswordRecoveryRepository repository,
        IPasswordHasher<UserDataModel> hasher, IPasswordPolicy policy, OtpSecurityService otp)
    {
        _users = users; _repository = repository; _hasher = hasher; _policy = policy; _otp = otp;
    }

    // لا بحث عن المستخدم هنا: نفس العمل ونفس الزمن للجميع
    public Task RequestOtpAsync(string email, string channel, string ip)
    {
        var normalized = Normalize(email);
        return _repository.EnqueueAsync(_otp.ComputeAccountKey(normalized), normalized, channel, ip);
    }

    public async Task<RecoveryStatus> ConfirmAsync(
        string email, string otp, string newPassword, string ip, CancellationToken ct)
    {
        // لا يعتمد على وجود الحساب
        if (!await _policy.IsAcceptableAsync(newPassword, ct)) return RecoveryStatus.WeakPassword;

        var normalized = Normalize(email);
        var user = await _users.GetByEmailAsync(normalized);
        var hash = _otp.ComputeHash(OtpPurpose.PasswordRecovery, user?.UserId ?? 0, otp);

        var verified = await _repository.VerifyOtpAsync(
            user?.UserId, _otp.ComputeAccountKey(normalized), hash, ip);
        if (!verified || user is null) return RecoveryStatus.Invalid;

        // فقط بعد نجاح OTP
        if (_hasher.VerifyHashedPassword(user, user.PasswordHash, newPassword) != PasswordVerificationResult.Failed)
            return RecoveryStatus.SamePassword;

        var newHash = _hasher.HashPassword(user, newPassword);
        return await _repository.ResetAsync(user.UserId, hash, newHash, ip)
            ? RecoveryStatus.Success
            : RecoveryStatus.Invalid;
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}