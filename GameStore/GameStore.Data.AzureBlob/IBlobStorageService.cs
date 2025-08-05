namespace GameStore.Data.AzureBlob;

public interface IBlobStorageService
{
    Task<string> UploadAsync(string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default);

    Task<Stream> DownloadAsync(string fileName, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string fileName, CancellationToken cancellationToken = default);
}
