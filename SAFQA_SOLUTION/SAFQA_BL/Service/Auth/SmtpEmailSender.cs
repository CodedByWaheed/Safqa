using Microsoft.Extensions.Configuration;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Interfaces.Auth;
using System.Net;
using System.Net.Mail;

namespace SAFQA_BL.Services.Auth;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(string email,string subject,string body,CancellationToken cancellationToken = default)
    {
        var host = _configuration["Email:SmtpHost"];
        var port = _configuration.GetValue<int>("Email:SmtpPort");
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];
        var from = _configuration["Email:From"];

        if (string.IsNullOrWhiteSpace(host) ||string.IsNullOrWhiteSpace(username) ||string.IsNullOrWhiteSpace(password) ||string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException(
                "Email provider configuration is incomplete.");
        }

        using var message = new MailMessage(from, email)
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(username, password)
        };

        cancellationToken.ThrowIfCancellationRequested();

        await client.SendMailAsync(message);
    }
}