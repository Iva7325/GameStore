using System.Text.Json;
using Azure.Messaging.ServiceBus;
using GameStore.Data.AzureBlob.NotificationService.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.AzureBlob.NotificationService.AzureServiceBus;
public class EmailQueueConsumer(
    ServiceBusClient client,
    IEmailNotificationService emailService,
    IConfiguration config,
    ILogger<EmailQueueConsumer> logger) : BackgroundService
{
    private readonly ServiceBusProcessor _processor = client.CreateProcessor(config["AzureServiceBus:EmailQueueName"], new ServiceBusProcessorOptions());
    private readonly IEmailNotificationService _emailService = emailService;
    private readonly ILogger<EmailQueueConsumer> _logger = logger;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor.ProcessMessageAsync += HandleMessageAsync;
        _processor.ProcessErrorAsync += HandleErrorAsync;
        return _processor.StartProcessingAsync(stoppingToken);
    }

    private async Task HandleMessageAsync(ProcessMessageEventArgs args)
    {
        var json = args.Message.Body.ToString();
        var queueMessage = JsonSerializer.Deserialize<EmailNotificationMessage>(json);

        if (queueMessage != null)
        {
            try
            {
                await _emailService.SendEmailAsync(new EmailNotificationMessage
                {
                    To = queueMessage.To,
                    Subject = queueMessage.Subject,
                    Body = queueMessage.Body,
                    IsHtml = queueMessage.IsHtml,
                });

                await args.CompleteMessageAsync(args.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process email message.");
                await args.AbandonMessageAsync(args.Message);
            }
        }
    }

    private Task HandleErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Azure Service Bus error.");
        return Task.CompletedTask;
    }
}
