using GameStore.Data.AzureBlob.NotificationService.Email;

namespace GameStore.Data.AzureBlob.NotificationService.AzureServiceBus;
public interface IEmailQueuePublisher
{
    Task QueueEmailAsync(EmailNotificationMessage message, CancellationToken cancellationToken = default);
}
