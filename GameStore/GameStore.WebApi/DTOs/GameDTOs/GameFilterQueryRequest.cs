namespace GameStore.WebApi.DTOs.GameDTOs;

public class GameFilterQueryRequest
{
    public List<Guid>? Genres { get; set; }

    public List<Guid>? Platforms { get; set; }

    public List<Guid>? Publishers { get; set; }

    public int? MaxPrice { get; set; }

    public int? MinPrice { get; set; }

    public string? Name { get; set; }

    public string? DatePublishing { get; set; }

    public string? Sort { get; set; }

    public int? Page { get; set; }

    public string? PageCount { get; set; }

    public string? Trigger { get; set; }
}
