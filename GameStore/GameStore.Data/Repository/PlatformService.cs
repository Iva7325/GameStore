using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;

public class PlatformService(GameStoreDbContext context, ILogger<PlatformService> logger) : IPlatformService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<PlatformService> _logger = logger;

    // Get all platforms
    public async Task<List<Platform>> GetPlatformAllAsync(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPlatformAllAsync)} started");

        var platforms = await _context.Platforms
            .Include(p => p.GamePlatforms)
            .AsNoTracking()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetPlatformAllAsync)} completed, Retrieved {platforms.Count} platforms from repository");

        return platforms;
    }

    // Get platform by ID
    public async Task<Platform?> GetPlatformByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPlatformByIdAsync)} started");

        var platform = await _context.Platforms
            .Include(p => p.GamePlatforms)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, token);

        _logger.LogServiceInfo($"{nameof(GetPlatformByIdAsync)} completed, Retrieved platform with ID {id} from repository");

        return platform;
    }

    // Create a new platform
    public async Task<Platform> CreatePlatformAsync(Platform platform, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(CreatePlatformAsync)} started");

        _context.Platforms.Add(platform);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(CreatePlatformAsync)} completed, Created platform with ID {platform.Id}");

        return platform;
    }

    // Update an existing platform
    public async Task UpdatePlatformAsync(Platform platform, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(UpdatePlatformAsync)} started");

        Platform existingPlatform = await FindPlatformByIdAsync(platform.Id, token);

        UpdatePlatformProperties(existingPlatform, platform);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(UpdatePlatformAsync)} completed, Updated platform with ID {platform.Id}");
    }

    // Delete platform by ID
    public async Task DeletePlatformAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(DeletePlatformAsync)} started");

        Platform existingPlatform = await FindPlatformByIdAsync(id, token);

        _context.Platforms.Remove(existingPlatform);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(DeletePlatformAsync)} completed, Deleted platform with ID {id}");
    }

    public async Task<bool> PlatformTypeExistsAsync(string type, CancellationToken token)
    {
        var platforms = await GetPlatformAllAsync(token);
        return platforms.Any(p => string.Equals(p.Type, type, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<Platform> FindPlatformByIdAsync(Guid id, CancellationToken token)
    {
        return await _context.Platforms.FindAsync([id], token)
            ?? throw new KeyNotFoundException($"Platform with ID '{id}' was not found.");
    }

    // Helper method to update platform properties
    private static void UpdatePlatformProperties(Platform target, Platform source)
    {
        target.Type = source.Type;
    }
}
