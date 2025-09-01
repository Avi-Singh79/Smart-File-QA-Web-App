namespace Domain;

public class FileRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FileName { get; set; } = default!;
    public string AzureBlobName { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string BlobUrl { get; set; } = default!;
    public List<PromptRecord> Prompts { get; set; } = new();
}
