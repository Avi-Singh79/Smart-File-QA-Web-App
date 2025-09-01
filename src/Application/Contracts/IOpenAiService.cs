namespace Application.Contracts;

public interface IOpenAiService
{
    Task<string> AskAsync(string prompt, string? contextUrl = null, CancellationToken ct = default);
}