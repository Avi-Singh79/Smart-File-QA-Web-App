using Azure.Storage.Blobs;
using Application.DTOs;
using Domain;
using Infrastructure.Persistence;
using Application.Contracts;
using Microsoft.EntityFrameworkCore;

public class UploadService : IUploadService
{
    private readonly AppDbContext _db;
    private readonly BlobServiceClient _blobService;

    public UploadService(AppDbContext db, BlobServiceClient blobService)
    {
        _db = db;
        _blobService = blobService;
    }

   public async Task<FileUploadDto> UploadAsync(FileUploadDto dto)
{
    if (dto.FileBytes == null || dto.FileBytes.Length == 0)
        throw new ArgumentException("File is empty", nameof(dto.FileBytes));

    var container = _blobService.GetBlobContainerClient("uploads");
    await container.CreateIfNotExistsAsync();

    var blobName = $"{Guid.NewGuid()}_{dto.FileName}";
    var blobClient = container.GetBlobClient(blobName);

    using var ms = new MemoryStream(dto.FileBytes);
    await blobClient.UploadAsync(ms, overwrite: true);

    var record = new FileRecord
    {
        Id = Guid.NewGuid(),
        FileName = dto.FileName,
        ContentType = dto.ContentType,
        BlobUrl = blobClient.Uri.ToString(),
        AzureBlobName = blobName,  
        Email = dto.Email
    };

    _db.FileRecords.Add(record);
    await _db.SaveChangesAsync();

    return new FileUploadDto
    {
        Id = record.Id,
        FileName = record.FileName,
        ContentType = record.ContentType,
        Email = record.Email,
        StorageUrl = record.BlobUrl
    };
}

    public async Task<List<FileUploadDto>> GetAllAsync()
    {
        return await _db.FileRecords.Select(f => new FileUploadDto
        {
            Id = f.Id,
            FileName = f.FileName,
            ContentType = f.ContentType,
            Email = f.Email,
            StorageUrl = f.BlobUrl
        }).ToListAsync();
    }
}
