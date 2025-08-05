using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using GameStore.Data.AzureBlob.Options;
using Microsoft.Extensions.Options;

namespace GameStore.Data.AzureBlob;

public class BlobStorageService(IOptions<BlobStorageOptions> blobStorage) : IBlobStorageService
{
    private readonly BlobStorageOptions _blobStorageOptions = blobStorage.Value;

    public async Task<string> UploadAsync(string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(fileName);
        await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: cancellationToken);
        return blobClient.Uri.ToString();
    }

    public async Task<Stream> DownloadAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(fileName);

        if (!await blobClient.ExistsAsync(cancellationToken))
        {
            return Stream.Null;
        }

        var response = await blobClient.DownloadAsync(cancellationToken);
        return response.Value.Content;
    }

    public async Task<bool> DeleteAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(fileName);
        var result = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        return result.Value;
    }

    private BlobClient GetBlobClient(string fileName)
    {
        var blobServiceClient = new BlobServiceClient(_blobStorageOptions.ConnectionString);
        var containerClient = blobServiceClient.GetBlobContainerClient(_blobStorageOptions.ContainerName);
        containerClient.CreateIfNotExists(PublicAccessType.None); // Optional: configure access type
        return containerClient.GetBlobClient(fileName);
    }
}