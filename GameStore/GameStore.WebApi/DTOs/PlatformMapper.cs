using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.PlatformDTOs;

namespace GameStore.WebApi.DTOs;

public class PlatformMapper : IPlatformMapper
{
    public Platform MapRequestToPlatform(PlatformRequest request)
    {
        return new Platform
        {
            Type = request.Platform.Type,
        };
    }

    public PlatformDtoWithId MapPlatformToDtoWithId(Platform platform)
    {
        return new PlatformDtoWithId
        {
            Id = platform.Id,
            Type = platform.Type,
        };
    }
}
