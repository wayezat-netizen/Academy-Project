using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ZamZamAcademy.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    private readonly string _senderEmail;
    private readonly string _senderName;
    private readonly string _appPassword;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly bool _enableSsl;

    public EmailService(IConfiguration config)
    {
        _config = config;
        var section = _config.GetSection("EmailSettings");
        _senderEmail = section["SenderEmail"] ?? string.Empty;
        _senderName = section["SenderName"] ?? string.Empty;

        var configuredPassword = section["AppPassword"] ?? string.Empty;
        _appPassword = Environment.GetEnvironmentVariable("EMAIL_APP_PASSWORD")
            ?? Environment.GetEnvironmentVariable("EmailSettings__AppPassword")
            ?? configuredPassword;

        _smtpHost = section["SmtpHost"] ?? "smtp.gmail.com";
        _smtpPort = int.TryParse(section["SmtpPort"], out var p) ? p : 587;
        _enableSsl = bool.TryParse(section["EnableSsl"], out var enableSsl) ? enableSsl : true;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(_senderEmail))
            throw new InvalidOperationException("Email sender is not configured. Set EmailSettings:SenderEmail.");

        if (string.IsNullOrWhiteSpace(_appPassword)
            || _appPassword.Contains("YOUR_GMAIL_APP_PASSWORD", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "SMTP credentials are not configured. Set a valid Gmail App Password in EmailSettings:AppPassword or EMAIL_APP_PASSWORD environment variable.");
        }

        using var client = new SmtpClient(_smtpHost, _smtpPort)
        {
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            EnableSsl = _enableSsl,
            Credentials = new NetworkCredential(_senderEmail, _appPassword)
        };

        using var msg = new MailMessage()
        {
            From = new MailAddress(_senderEmail, _senderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };

        msg.To.Add(new MailAddress(toEmail));

        await client.SendMailAsync(msg);
    }
}