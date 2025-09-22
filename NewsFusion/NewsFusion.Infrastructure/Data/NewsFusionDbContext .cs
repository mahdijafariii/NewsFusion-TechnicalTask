using Microsoft.EntityFrameworkCore;
using NewsFusion.Domain;

namespace NewsFusion.Infrastructure;

public class NewsFusionDbContext : DbContext
{
    public NewsFusionDbContext(DbContextOptions<NewsFusionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Reporter> Reporters { get; set; }
    public DbSet<Article> Articles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Reporter>()
            .HasKey(r => r.ReporterId);

        modelBuilder.Entity<Article>()
            .HasKey(a => a.ArticleId);

        modelBuilder.Entity<Article>()
            .HasOne(a => a.Reporter)
            .WithMany(r => r.Articles)
            .HasForeignKey(a => a.ReporterId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}