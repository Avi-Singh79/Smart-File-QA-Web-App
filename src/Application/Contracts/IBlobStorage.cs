using Domain;
namespace Application.Contracts;

public interface IBlobStorage
{
    Task<(string blobName, Uri url)> UploadFileAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
    Task<Uri> GetReadUriAsync(string blobName, TimeSpan lifetime, CancellationToken ct = default);
}