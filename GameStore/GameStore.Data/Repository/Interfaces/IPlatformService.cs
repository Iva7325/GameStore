using GameStore.Data.Entities;

namespace GameStore.Data.Repository.Interfaces;

public interface IPlatformService
{
    Task<List<Platform>> GetPlatformAllAsync(CancellationToken token = default);

    Task<Platform?> GetPlatformByIdAsync(Guid id, CancellationToken token = default);

    Task<Platform> CreatePlatformAsync(Platform platform, CancellationToken token = default);

    Task UpdatePlatformAsync(Platform platform, CancellationToken token = default);

    Task DeletePlatformAsync(Guid id, CancellationToken token = default);

    Task<bool> PlatformTypeExistsAsync(string type, CancellationToken token);
}
