namespace Application.DTOs;

public class FileUploadDto
{
   public Guid Id { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string Email { get; set; }
        public byte[] FileBytes { get; set; } 
        public string StorageUrl { get; set; } 
}