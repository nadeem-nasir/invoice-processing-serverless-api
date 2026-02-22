using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace AzureFuncs.InvoiceProcessingServerlessAPI.Extensions;

public static class BlobContainerClientExtensions
{
    public static async Task<T> DownloadBlobFromStreamAsync<T>(this BlobContainerClient blobContainerClient, string blobPath, CancellationToken cancellationToken)
    {
        var blobClient = blobContainerClient.GetBlobClient(blobPath);
        BlobOpenReadOptions readOptions = new(allowModifications: false);
        using var stream = await blobClient.OpenReadAsync(readOptions, cancellationToken);

        return await JsonSerializer.DeserializeAsync<T>(utf8Json: stream, cancellationToken: cancellationToken) ?? default!;
    }
}
