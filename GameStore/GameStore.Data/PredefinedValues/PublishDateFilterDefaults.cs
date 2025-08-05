namespace GameStore.Data.PredefinedValues;
public static class PublishDateFilterDefaults
{
    public static readonly IReadOnlyDictionary<PublishDateFilter, string> Options = new Dictionary<PublishDateFilter, string>
    {
        { PublishDateFilter.LastWeek, "last week" },
        { PublishDateFilter.LastMonth, "last month" },
        { PublishDateFilter.LastYear, "last year" },
        { PublishDateFilter.TwoYears, "2 years" },
        { PublishDateFilter.ThreeYears, "3 years" },
    };

    public static PublishDateFilter GetSortingOptionFromDisplayName(string displayName)
    {
        return Options
            .FirstOrDefault(kvp => kvp.Value.Equals(displayName, StringComparison.OrdinalIgnoreCase))
            .Key;
    }
}