namespace Domain;
public class PromptRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FileRecordId { get; set; }
    public string PromptText { get; set; } = default!;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
   public List<AnswerRecord> Answers { get; set; } = new();
}