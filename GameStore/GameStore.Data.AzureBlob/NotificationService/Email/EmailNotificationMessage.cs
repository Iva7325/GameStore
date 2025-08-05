namespace GameStore.Data.AzureBlob.NotificationService.Email;
public class EmailNotificationMessage
{
    public string To { get; set; }

    public string Subject { get; set; }

    public string Body { get; set; }

    public bool IsHtml { get; set; } = true;
}