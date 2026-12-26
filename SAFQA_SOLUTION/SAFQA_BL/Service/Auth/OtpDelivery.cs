// SAFQA_BL/Service/Auth/OtpDelivery.cs
using SAFQA_DL.Models;
namespace SAFQA_BL.Services.Auth;

public static class OtpDelivery
{
    public static string? DestinationFor(this PasswordChangeChannelModel c, string channel) => channel switch
    {
        "Email" when c.EmailVerified && !string.IsNullOrWhiteSpace(c.Email) => c.Email,
        "Sms" when c.PhoneVerified && !string.IsNullOrWhiteSpace(c.Phone) => c.Phone,
        _ => null
    };

    //public static string EmailBody(string title, string otp) => $"""
    //    <div style="max-width:450px;margin:auto;padding:25px;font-family:Arial;text-align:center">
    //      <h2>{title}</h2>
    //      <p>Your verification code is:</p>
    //      <p style="font-size:32px;font-weight:bold;letter-spacing:8px">{otp}</p>
    //      <p style="font-size:13px;color:#888">Do not share this code with anyone.</p>
    //    </div>
    //    """;
    public static string EmailBody(string title, string otp) => $"""
        <!DOCTYPE html>
         <html>
         <head><meta name='viewport' content='width=device-width,initial-scale=1'></head>
         <body style='margin:0;padding:20px 10px;background:#f4f4f4;font-family:Arial,sans-serif;'>
         <div style='max-width:450px;margin:auto;padding:25px 15px;background:#fff;border-radius:12px;text-align:center;box-sizing:border-box;'>
         <h2 style='color:#1c1c1c;'>{title}</h2>
         <p style='font-size:16px;color:#555;'>Your verification code is:</p>
         <div style='margin:25px 0;'>{string.Join("", otp.ToString().Select(d => $@"<span style='display:inline-block;width:38px;max-width:10vw;height:50px;line-height:50px;margin:3px;border:1px solid #d9b84c;border-radius:8px;background:#f9f9f9;color:#1c1c1c;font-size:24px;font-weight:bold;'>{d}</span>"))}</div>
         <p style='font-size:13px;color:#888;'>Do not share this code with anyone.</p>
         <p style='font-size:12px;color:#aaa;margin-top:25px;'>SAFQA - Secure Account Verification</p>
         </div>
         </body>
         </html>
        """;
}