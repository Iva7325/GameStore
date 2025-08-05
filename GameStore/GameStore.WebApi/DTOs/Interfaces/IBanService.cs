using GameStore.Data.PredefinedValues;

namespace GameStore.WebApi.DTOs.Interfaces;

public interface IBanService
{
    void BanUser(string name, BanDurations duration);

    bool IsUserBanned(string name);

    BanDurations MapRequestStringToBanDuration(string duration);
}
