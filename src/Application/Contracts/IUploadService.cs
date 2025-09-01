using Domain;
using Application.DTOs;

namespace Application.Contracts;

public interface IUploadService
{
    Task<FileUploadDto> UploadAsync(FileUploadDto dto);
    Task<List<FileUploadDto>> GetAllAsync();
}
