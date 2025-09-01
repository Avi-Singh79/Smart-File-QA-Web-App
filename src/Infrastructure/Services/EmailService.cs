using MailKit.Net.Smtp;
using MimeKit;
using Application.Contracts;
using Microsoft.Extensions.Configuration;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config) => _config = config;

    public async Task SendAsync(string to, string subject, string body, byte[] attachment, string filename)
    {
        var msg = new MimeMessage();
        msg.From.Add(MailboxAddress.Parse(_config["SMTP_FROM"] ?? "no-reply@example.com"));
        msg.To.Add(MailboxAddress.Parse(to));
        msg.Subject = subject;

        var builder = new BodyBuilder { TextBody = body };
        builder.Attachments.Add(filename, attachment);
        msg.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_config["SMTP_HOST"], int.Parse(_config["SMTP_PORT"] ?? "587"));
        await client.AuthenticateAsync(_config["SMTP_USER"], _config["SMTP_PASS"]);
        await client.SendAsync(msg);
        await client.DisconnectAsync(true);
    }
}
