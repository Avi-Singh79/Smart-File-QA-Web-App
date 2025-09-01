using Application.Contracts;
using Application.DTOs;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Domain;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var storageConn = builder.Configuration["AZURE_STORAGE_CONNECTION_STRING"]
                  ?? builder.Configuration.GetConnectionString("AzureStorage");
builder.Services.AddSingleton(_ => new BlobServiceClient(storageConn));
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

builder.Services.AddScoped<IUploadService, UploadService>();
builder.Services.AddScoped<IPDFService, PdfService>();
builder.Services.AddHttpClient<OpenAiService>();
builder.Services.AddScoped<IOpenAiService, OpenAiService>();
builder.Services.AddScoped<IEmailService, EmailService>();

var corsPolicy = "AllowAll";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicy, policy =>
    {
        policy
            .WithOrigins(
                "https://miniature-robot-j77xgwqgjw7c59p-4200.app.github.dev",
                "https://miniature-robot-j77xgwqgjw7c59p-5000.app.github.dev",
                "https://miniature-robot-j77xgwqgjw7c59p-5001.app.github.dev"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SPA API", Version = "v1" });
});

var app = builder.Build();
app.Use(async (context, next) =>
{
    var logger = app.Logger;
    logger.LogInformation("➡️ Incoming request: {method} {url}", context.Request.Method, context.Request.Path);

    await next();

    logger.LogInformation("⬅️ Response: {statusCode}", context.Response.StatusCode);
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SPA API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseRouting();         
app.UseCors(corsPolicy);   
// app.UseAuthentication(); 
// app.UseAuthorization();  

app.MapPost("/api/uploads", async (HttpRequest request, IUploadService service) =>
{
    var form = await request.ReadFormAsync();
    var file = form.Files.FirstOrDefault();
    var email = form["email"].ToString();

    if (file is null || file.Length == 0) return Results.BadRequest("No file uploaded.");
    if (string.IsNullOrWhiteSpace(email)) return Results.BadRequest("Email is required.");

    await using var ms = new MemoryStream();
    await file.CopyToAsync(ms);

    var dto = new FileUploadDto
    {
        FileName = file.FileName,
        ContentType = file.ContentType,
        Email = email,
        FileBytes = ms.ToArray()
    };

    var saved = await service.UploadAsync(dto);
    return Results.Ok(saved);
});

app.MapGet("/api/files", async (IUploadService service) =>
{
    var list = await service.GetAllAsync();
    return Results.Ok(list);
});

app.MapGet("/api/report", async (Guid id, IPDFService reports) =>
{
    var pdf = await reports.BuildPdfAsync(id);
    return Results.File(pdf, "application/pdf", "file-uploads-report.pdf");
});

app.MapPost("/api/{id:guid}/prompts", async (Guid id,
    PromptDto dto,
    IUploadService uploads,
    IOpenAiService openAi,
    AppDbContext db,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(dto.Prompt))
        return Results.BadRequest("prompt required");

    var file = await db.FileRecords.FindAsync(new object[] { id }, ct);
    if (file == null) return Results.NotFound();

    var prompt = new PromptRecord
    {
        FileRecordId = id,
        PromptText = dto.Prompt
    };
    db.PromptRecords.Add(prompt);
    await db.SaveChangesAsync(ct);

    var contextUrl = file.BlobUrl;
    var answerText = await openAi.AskAsync(dto.Prompt, contextUrl, ct);

    var ans = new AnswerRecord
    {
        PromptRecordId = prompt.Id,
        AnswerText = answerText
    };
    db.AnswerRecords.Add(ans);
    await db.SaveChangesAsync(ct);

    return Results.Ok(new
    {
        prompt = new
        {
            prompt.Id,
            prompt.FileRecordId,
            prompt.PromptText,
            prompt.CreatedOn
        },
        answer = new
        {
            ans.Id,
            ans.PromptRecordId,
            ans.AnswerText,
            ans.CreatedOn
        }
    });
});

app.MapPost("/api/{id:guid}/export", async (Guid id, IPDFService reports, IEmailService email, AppDbContext db, CancellationToken ct) =>
{
    var record = await db.FileRecords.FindAsync(new object[] { id }, ct);
    if (record == null) return Results.NotFound();

    var pdf = await reports.BuildPdfAsync(id, ct);
    await email.SendAsync(record.Email, "Your prompt record", "Attached PDF report.", pdf, "report.pdf");

    return Results.File(pdf, "application/pdf", "report.pdf"); 
});

app.Run();
