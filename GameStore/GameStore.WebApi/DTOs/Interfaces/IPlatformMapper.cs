using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.PlatformDTOs;

namespace GameStore.WebApi.DTOs.Interfaces;
public interface IPlatformMapper
{
    Platform MapRequestToPlatform(PlatformRequest request);

    PlatformDtoWithId MapPlatformToDtoWithId(Platform platform);
}