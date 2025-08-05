namespace GameStore.Data.AzureBlob.NotificationService;
public interface INotificationMethodService
{
    IEnumerable<string> GetAvailableMethods();
}
