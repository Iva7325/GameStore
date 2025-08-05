using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GameStore.Data.AzureBlob.NotificationService.Email;
public class SmtpEmailNotificationService(
    IOptions<SmtpSettings> settings,
    ILogger<SmtpEmailNotificationService> logger) : IEmailNotificationService
{
    private readonly SmtpSettings _settings = settings.Value;
    private readonly ILogger<SmtpEmailNotificationService> _logger = logger;

    public async Task SendEmailAsync(EmailNotificationMessage message, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient();
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_settings.From),
            Subject = message.Subject,
            Body = message.Body,
            IsBodyHtml = message.IsHtml,
        };

        mailMessage.To.Add(message.To);

        client.Host = _settings.Host;
        client.Port = _settings.Port;
        client.EnableSsl = _settings.EnableSsl;
        client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);

        _logger.LogInformation("Sending email to {To}", message.To);

        await client.SendMailAsync(mailMessage, cancellationToken);
    }
}
