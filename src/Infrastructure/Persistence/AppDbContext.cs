using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<FileRecord> FileRecords => Set<FileRecord>();
    public DbSet<PromptRecord> PromptRecords => Set<PromptRecord>();
    public DbSet<AnswerRecord> AnswerRecords => Set<AnswerRecord>();
}
