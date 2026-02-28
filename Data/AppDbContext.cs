using Microsoft.EntityFrameworkCore;
using NexusHub.Models;

namespace NexusHub.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TranslationProject> TranslationProjects => Set<TranslationProject>();
    public DbSet<TranslationTask> TranslationTasks => Set<TranslationTask>();
}
