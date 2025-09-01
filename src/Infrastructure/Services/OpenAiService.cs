using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Application.DTOs; 
using Application.Contracts;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class OpenAiService : IOpenAiService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    public OpenAiService(IConfiguration config, HttpClient http)
    {
        _http = http;
        _apiKey = config["OPENAI_API_KEY"] ?? throw new InvalidOperationException("OpenAI key is missing");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<string> AskAsync(string prompt, string? contextUrl = null, CancellationToken ct = default)
    {
        var fullPrompt = string.IsNullOrEmpty(contextUrl) ? prompt : $"{prompt}\n\nContext: {contextUrl}";

        var payload = new
        {
            model = "gpt-4o-mini",
            // messages = new[] { new { role = "user", content = fullPrompt } },
            messages = new[] {
                // new { role = "system", content = "You are a helpful assistant that summarizes and confirms received files." },
                new { role = "user", content = $"Confirm 'OK' if you can see my content: {contextUrl}" }
                },
            max_tokens = 5
        };

        try
        {
            var json = JsonSerializer.Serialize(payload);
            var res = await _http.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(json, Encoding.UTF8, "application/json"),
                ct);

            if (res.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                return "OpenAI rate limit reached, showing fallback answer instead.";

            res.EnsureSuccessStatusCode();

            using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content ?? string.Empty;
        }
        catch (Exception ex)
        {
            return $"OpenAI request failed: {ex.Message}";
        }
    }

}
