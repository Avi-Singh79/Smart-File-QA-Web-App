namespace Domain;
public class AnswerRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PromptRecordId { get; set; }
    public string AnswerText { get; set; } = default!;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}