namespace GameStore.Data.Repository;
public class ServiceResult
{
    public bool Succeeded { get; init; }

    public string? ErrorMessage { get; init; }

    public static ServiceResult Success() => new() { Succeeded = true };

    public static ServiceResult Fail(string error) => new() { Succeeded = false, ErrorMessage = error };
}
