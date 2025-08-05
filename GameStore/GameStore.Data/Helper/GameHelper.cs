using System.Text.Json;
using System.Text.RegularExpressions;
using GameStore.Data.DTO;
using GameStore.Data.Entities;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Helper;

public static partial class GameHelper
{
    private static readonly string DefaultDownloadDirectory = Path.GetTempPath();

    // Cache the JsonSerializerOptions instance to avoid creating a new one for every serialization operation
    private static readonly JsonSerializerOptions CachedJsonSerializerOptions = new()
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Returns the provided key if not null or empty.
    /// Otherwise, generates a key based on the game name.
    /// </summary>
    public static string GetOrGenerateKey(Game game)
    {
        return !string.IsNullOrWhiteSpace(game.Key) ? game.Key : GenerateKeyFromName(game.Name);
    }

    /// <summary>
    /// Creates a .txt file with '_' prefix containing serialized game content.
    /// </summary>
    public static string GenerateGameFile(Game game)
    {
        ValidateGame(game);

        if (!Directory.Exists(DefaultDownloadDirectory))
        {
            throw new DirectoryNotFoundException($"The directory '{DefaultDownloadDirectory}' does not exist.");
        }

        var fileName = $"_{SanitizeFileName(game.Name)}.txt";
        var filePath = Path.Combine(DefaultDownloadDirectory, fileName);

        string serializedContent = JsonSerializer.Serialize(game, CachedJsonSerializerOptions);

        File.WriteAllText(filePath, serializedContent);

        return filePath;
    }

    public static void LogServiceInfo<T>(this ILogger<T> logger, string message)
    {
        logger.LogInformation("DataAccess Layer: -> {ClassName}: -> {Log}", typeof(T).Name, message);
    }

    public static void LogServiceWarning<T>(this ILogger<T> logger, string message)
    {
        logger.LogWarning("DataAccess Layer: -> {ClassName}: -> {Log}", typeof(T).Name, message);
    }

    public static List<GameDtoWithIdAndPublisherId> MapGamesToDtosWithIdAndPublisherId(List<Game> games)
    {
        var gameDtos = games.Select(MapGameToDtoWithIdAndPublisherId).ToList();

        return gameDtos;
    }

    public static GameDtoWithIdAndPublisherId MapGameToDtoWithIdAndPublisherId(Game game)
    {
        return new GameDtoWithIdAndPublisherId
        {
            Id = game.Id.ToString(),
            Name = game.Name,
            Key = game.Key,
            Description = game.Description,
            Price = game.Price,
            UnitInStock = game.UnitInStock,
            Discount = game.Discount,
            PublisherId = game.PublisherId,
        };
    }

    /// <summary>
    /// Generates a user-friendly URL-safe key from the game name.
    /// </summary>
    private static string GenerateKeyFromName(string gameName)
    {
        if (string.IsNullOrWhiteSpace(gameName))
        {
            throw new ArgumentException("Game name cannot be null or empty.", nameof(gameName));
        }

        string key = gameName.Trim().ToLowerInvariant();

        // Replace spaces and underscores with hyphens
        key = GenerateSpaceOrUnderscoreRegex().Replace(key, "-");

        // Remove invalid characters
        key = GenerateInvalidUrlCharsRegex().Replace(key, string.Empty);

        // Trim hyphens
        key = key.Trim('-');

        return key;
    }

    private static void ValidateGame(Game game)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (string.IsNullOrWhiteSpace(game.Name))
        {
            throw new ArgumentException("Game name cannot be null or empty.", nameof(game));
        }
    }

    private static string SanitizeFileName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '-');
        }

        return name.Trim();
    }

    [GeneratedRegex(@"[\s_]+", RegexOptions.Compiled)]
    private static partial Regex GenerateSpaceOrUnderscoreRegex();

    [GeneratedRegex(@"[^a-z0-9\-]", RegexOptions.Compiled)]
    private static partial Regex GenerateInvalidUrlCharsRegex();
}
