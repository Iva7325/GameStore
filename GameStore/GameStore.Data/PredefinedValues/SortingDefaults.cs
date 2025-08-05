namespace GameStore.Data.PredefinedValues;
public static class SortingDefaults
{
    public static readonly IReadOnlyDictionary<SortingOption, string> Options = new Dictionary<SortingOption, string>
    {
        { SortingOption.MostPopular, "Most popular" },
        { SortingOption.MostCommented, "Most commented" },
        { SortingOption.PriceAsc, "Price ASC" },
        { SortingOption.PriceDesc, "Price DESC" },
        { SortingOption.Newest, "New" },
    };

    public static SortingOption GetSortingOptionFromDisplayName(string displayName)
    {
        return Options
            .FirstOrDefault(kvp => kvp.Value.Equals(displayName, StringComparison.OrdinalIgnoreCase))
            .Key;
    }
}
