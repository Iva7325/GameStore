namespace GameStore.Data.AzureBlob.NotificationService.Email;
public interface IEmailNotificationService
{
    Task SendEmailAsync(EmailNotificationMessage message, CancellationToken cancellationToken = default);
}
