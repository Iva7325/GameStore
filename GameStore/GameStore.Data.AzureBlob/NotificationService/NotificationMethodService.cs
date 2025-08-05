using System.Globalization;

namespace GameStore.Data.AzureBlob.NotificationService;
public class NotificationMethodService : INotificationMethodService
{
    public IEnumerable<string> GetAvailableMethods()
    {
        return Enum.GetValues(typeof(NotificationMethod))
                   .Cast<NotificationMethod>()
                   .Select(m => m.ToString().ToLower(CultureInfo.CurrentCulture));
    }
}