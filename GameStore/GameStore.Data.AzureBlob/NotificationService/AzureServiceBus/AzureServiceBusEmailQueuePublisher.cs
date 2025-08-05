using System.Text.Json;
using Azure.Messaging.ServiceBus;
using GameStore.Data.AzureBlob.NotificationService.Email;
using Microsoft.Extensions.Configuration;

namespace GameStore.Data.AzureBlob.NotificationService.AzureServiceBus;
public class AzureServiceBusEmailQueuePublisher(ServiceBusClient client, IConfiguration config) : IEmailQueuePublisher
{
    private readonly ServiceBusSender _sender = client.CreateSender(config["AzureServiceBus:EmailQueueName"]);

    public async Task QueueEmailAsync(EmailNotificationMessage message, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(message);
        var serviceBusMessage = new ServiceBusMessage(json);
        await _sender.SendMessageAsync(serviceBusMessage, cancellationToken);
    }
}
