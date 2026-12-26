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

        if (m.Channel == "Email")
        {
            var body = """
<div style="margin:0;padding:30px 15px;background:#F7F3EA;font-family:Arial,sans-serif">
  <div style="max-width:440px;margin:auto;padding:30px;background:#fff;border-radius:8px;color:#292929">
    <h1 style="margin:0;color:#292929;font-size:26px">SAFQA<span style="color:#E0A526">.</span></h1>
    <div style="width:40px;height:3px;background:#E0A526;margin:20px 0"></div>
    <h2 style="font-size:21px;margin:0 0 12px">Password Reset Successful</h2>
    <p style="font-size:14px;line-height:1.8;color:#555">
      Your SAFQA account password has been successfully changed.
    </p>
    <div style="margin-top:25px;padding:16px;background:#F7F3EA;border-left:3px solid #E0A526">
      <strong style="font-size:14px">Wasn't you?</strong>
      <p style="margin:8px 0 0;font-size:13px;line-height:1.7;color:#555">
        If you didn't make this change, contact SAFQA support immediately to secure your account.
      </p>
    </div>
    <p style="margin:25px 0 0;font-size:11px;color:#999">
      Automated security notification. Please do not reply.
    </p>
    <div style="margin-top:20px;padding-top:15px;border-top:1px solid #eee;font-size:11px;color:#999">
      SAFQA Account Security
    </div>
  </div>
</div>
""";

            await _email.SendAsync(to, "SAFQA | Security Alert", body, ct);
        }
        else
        {
            await _sms.SendAsync(
                to,
                "Your SAFQA password was reset. If this wasn't you, contact support immediately.",
                ct);
        }
    }
    //private async Task SendAlertAsync(RecoveryMessage m, CancellationToken ct)
    //{
    //    var to = (await _channels.GetChannelsAsync(m.UserId!.Value))?.DestinationFor(m.Channel);
    //    if (to is null) return;

    //    const string text = "Your SAFQA password was reset. If this was not you, contact support now.";
    //    if (m.Channel == "Email") await _email.SendAsync(to, "SAFQA security alert", $"<p>{text}</p>", ct);
    //    else await _sms.SendAsync(to, text, ct);
    //}
}