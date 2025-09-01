namespace Application.DTOs;
public class answerDto
{
    public Guid Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public List<string> Answers { get; set; } = new(); 
}
