using Application.Contracts;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace Infrastructure.Services;

public class PdfService : IPDFService
{
    private readonly AppDbContext _dbContext;

    public PdfService(AppDbContext context)
    {
        _dbContext = context;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> BuildPdfAsync(Guid id, CancellationToken ct = default)
    {
        var record = await _dbContext.FileRecords
            .Include(x => x.Prompts)
                .ThenInclude(p => p.Answers)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (record == null)
            throw new InvalidOperationException("Record not found");

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(24);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(t => t.FontSize(11));

                page.Header().Text($"Report for {record.FileName}")
                    .SemiBold().FontSize(18);

                page.Content().Column(col =>
                {
                    col.Item().Text($"File Name: {record.FileName}");
                    col.Item().Text($"Content Type: {record.ContentType}");
                    col.Item().Text($"Uploaded By: {record.Email}");
                    col.Item().Text($"Uploaded On: {record.CreatedOn:u}");
                    col.Item().Text($"Blob URL: {record.BlobUrl}")
                        .FontColor(Colors.Blue.Medium);

                    if (record.ContentType.StartsWith("image/"))
                    {
                        col.Item().Image(record.BlobUrl, ImageScaling.FitArea);
                    }

                    if (record.Prompts != null && record.Prompts.Any())
                    {
                        foreach (var prompt in record.Prompts)
                        {
                            col.Item().PaddingVertical(10).Element(c =>
                            {
                                c.Border(1).Padding(8).Column(inner =>
                                {
                                    inner.Item().Text("Prompt:").SemiBold();
                                    inner.Item().Text(prompt.PromptText);

                                    foreach (var ans in prompt.Answers)
                                    {
                                        inner.Item().Text("Answer:").SemiBold();
                                        inner.Item().Text(ans.AnswerText);
                                    }
                                });
                            });
                        }
                    }
                });

                page.Footer().AlignRight().Text(txt =>
                {
                    txt.Span("Generated: ");
                    txt.Span(DateTime.UtcNow.ToString("u"));
                });
            });
        });

        using var ms = new MemoryStream();
        doc.GeneratePdf(ms);
        return ms.ToArray();
    }
   
}
