using System.Globalization;
using GameStore.Data.Helper;
using GameStore.Data.PredefinedValues;
using GameStore.WebApi.DTOs.Interfaces;

namespace GameStore.WebApi.DTOs;

public class InMemoryBanService : IBanService
{
    private readonly Dictionary<string, DateTime> _bans = new(StringComparer.OrdinalIgnoreCase);

    public void BanUser(string name, BanDurations duration)
    {
        var expiresAt = DateTime.UtcNow.Add(duration.ToTimeSpan());

        _bans[name] = expiresAt;
    }

    public bool IsUserBanned(string name)
    {
        if (!_bans.TryGetValue(name, out var expiresAt))
        {
            return false;
        }

        if (DateTime.UtcNow > expiresAt)
        {
            _bans.Remove(name); // auto-unban after expiry
            return false;
        }

        return true;
    }

    public BanDurations MapRequestStringToBanDuration(string duration)
    {
        var sanitizedDuration = duration.Trim().Replace(" ", string.Empty).ToLower(CultureInfo.InvariantCulture);

        return sanitizedDuration switch
        {
            "1hour" => BanDurations.OneHour,
            "1day" => BanDurations.OneDay,
            "1week" => BanDurations.OneWeek,
            "1month" => BanDurations.OneMonth,
            "permanent" => BanDurations.Permanent,
            _ => throw new ArgumentException($"Invalid ban duration: {duration}", nameof(duration)),
        };
    }
}
