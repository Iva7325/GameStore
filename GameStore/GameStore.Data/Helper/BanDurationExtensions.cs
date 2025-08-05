using GameStore.Data.PredefinedValues;

namespace GameStore.Data.Helper;

public static class BanDurationExtensions
{
    public static string ToDisplayString(this BanDurations duration) => duration switch
    {
        BanDurations.OneHour => "1 hour",
        BanDurations.OneDay => "1 day",
        BanDurations.OneWeek => "1 week",
        BanDurations.OneMonth => "1 month",
        BanDurations.Permanent => "permanent",
        _ => throw new ArgumentOutOfRangeException(nameof(duration), duration, null),
    };

    public static TimeSpan ToTimeSpan(this BanDurations duration) => duration switch
    {
        BanDurations.OneHour => TimeSpan.FromHours(1),
        BanDurations.OneDay => TimeSpan.FromDays(1),
        BanDurations.OneWeek => TimeSpan.FromDays(7),
        BanDurations.OneMonth => TimeSpan.FromDays(30),
        BanDurations.Permanent => TimeSpan.FromDays(int.MaxValue),
        _ => throw new ArgumentOutOfRangeException(nameof(duration), duration, null),
    };
}