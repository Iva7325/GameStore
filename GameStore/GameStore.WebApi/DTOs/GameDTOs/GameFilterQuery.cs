namespace GameStore.WebApi.DTOs.GameDTOs;

public class GameFilterQuery
{
    public List<Guid>? GenreIds { get; set; }

    public List<Guid>? PlatformIds { get; set; }

    public List<Guid>? PublisherIds { get; set; }

    public double? MinPrice { get; set; }

    public double? MaxPrice { get; set; }

    public string? PublishDateFilter { get; set; } // "last week", "2 years", etc.

    public string? Name { get; set; }

    public string? SortBy { get; set; } // "Most popular", "Price ASC", etc.

    public int Page { get; set; } = 1;

    public string PageSize { get; set; } = "10"; // "10", "all", etc.

    public string? Trigger { get; set; } // "filter", "sort", etc.
}