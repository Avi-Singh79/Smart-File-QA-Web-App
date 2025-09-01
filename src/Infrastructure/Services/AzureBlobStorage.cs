using Application.Contracts;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public sealed class AzureBlobStorage : IBlobStorage
{
    private readonly BlobContainerClient _blobContainer;
    private readonly string _blobContainerName;

    public AzureBlobStorage(BlobServiceClient bsclient, IConfiguration con)
    {
        _blobContainerName = con["Storage:Container"] ?? "uploads";
        _blobContainer = bsclient.GetBlobContainerClient(_blobContainerName);
    }

    public async Task<(string blobName, Uri url)> UploadFileAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var safeName = Path.GetFileName(fileName);
        var ext = Path.GetExtension(safeName);
        var blobName = $"{DateTime.UtcNow:yyyy/MM/dd}/{Guid.NewGuid()}{ext}";

        await _blobContainer.CreateIfNotExistsAsync(cancellationToken: ct);

        var blob = _blobContainer.GetBlobClient(blobName);
        await blob.UploadAsync(content, new Azure.Storage.Blobs.Models.BlobUploadOptions
        {
            HttpHeaders = new Azure.Storage.Blobs.Models.BlobHttpHeaders { ContentType = contentType }
        }, ct);

        return (blobName, blob.Uri);
    }

    public Task<Uri> GetReadUriAsync(string blobName, TimeSpan lifetime, CancellationToken ct = default)
    {
        var blob = _blobContainer.GetBlobClient(blobName);

        if (blob.CanGenerateSasUri)
        {
            var sas = new BlobSasBuilder(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(lifetime))
            {
                BlobContainerName = _blobContainerName,
                BlobName = blobName
            };
            var sasUri = blob.GenerateSasUri(sas);
            return Task.FromResult(sasUri);
        }
        return Task.FromResult(blob.Uri);
    }
}
