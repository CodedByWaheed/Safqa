namespace SAFQA_BL.Interfaces.Auth;

public enum RecoveryStatus { Success, Invalid, WeakPassword, SamePassword }

public interface IPasswordRecoveryService
{
    Task RequestOtpAsync(string email, string channel, string ip);
    Task<RecoveryStatus> ConfirmAsync(string email, string otp, string newPassword, string ip, CancellationToken ct);
}

public interface IRecoveryDispatcher
{
    Task<bool> ProcessNextAsync(CancellationToken ct);
}

public interface IPasswordPolicy
{
    Task<bool> IsAcceptableAsync(string password, CancellationToken ct);
}