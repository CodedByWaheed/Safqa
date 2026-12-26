using SAFQA_BL.enums;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Services.Auth.PasswordChange;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services.Auth.PasswordRecovery;

public sealed class RecoveryDispatcher : IRecoveryDispatcher
{
    private readonly IRecoveryQueueRepository _queue;
    private readonly IUserRepository _users;
    private readonly IPasswordChangeRepository _channels;
    private readonly OtpSecurityService _otp;
    private readonly IEmailSender _email;
    private readonly ISmsSender _sms;

    public RecoveryDispatcher(IRecoveryQueueRepository queue, IUserRepository users,
        IPasswordChangeRepository channels, OtpSecurityService otp, IEmailSender email, ISmsSender sms)
    {
        _queue = queue; _users = users; _channels = channels; _otp = otp; _email = email; _sms = sms;
    }

    public async Task<bool> ProcessNextAsync(CancellationToken ct)
    {
        var message = await _queue.ClaimAsync();
        if (message is null) return false;

        if (message.Kind == "Alert") await SendAlertAsync(message, ct);
        else await SendOtpAsync(message, ct);

        // عند فشل الإرسال لا نصل إلى هنا، فتُعاد المحاولة (3 كحد أقصى)
        await _queue.MarkProcessedAsync(message.QueueId);
        return true;
    }

    private async Task SendOtpAsync(RecoveryMessage m, CancellationToken ct)
    {
        if (DateTime.UtcNow - m.CreatedAt > TimeSpan.FromMinutes(5)) return;

        var user = await _users.GetByEmailAsync(m.Email!);
        if (user is null || !user.IsActive) return;

        var to = (await _channels.GetChannelsAsync(user.UserId))?.DestinationFor(m.Channel);
        if (to is null) return;

        var code = _otp.GenerateOtp();
        var hash = _otp.ComputeHash(OtpPurpose.PasswordRecovery, user.UserId, code);
        if (!await _queue.IssueOtpAsync(m.QueueId, user.UserId, m.AccountKey!, m.Channel, hash)) return;

        if (m.Channel == "Email")
            await _email.SendAsync(to, "SAFQA Password Recovery",
                OtpDelivery.EmailBody("SAFQA Password Recovery", code), ct);
        else
            await _sms.SendAsync(to, $"SAFQA password recovery code: {code}.", ct);
    }

    private async Task SendAlertAsync(RecoveryMessage m, CancellationToken ct)
    {
        var to = (await _channels.GetChannelsAsync(m.UserId!.Value))?.DestinationFor(m.Channel);
        if (to is null) return;

        const string text = "Your SAFQA password was reset. If this was not you, contact support now.";
        if (m.Channel == "Email") await _email.SendAsync(to, "SAFQA security alert", $"<p>{text}</p>", ct);
        else await _sms.SendAsync(to, text, ct);
    }
}