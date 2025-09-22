using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NewsFusion.Infrastructure;

public class NewsFusionDbContextFactory : IDesignTimeDbContextFactory<NewsFusionDbContext>
{
    public NewsFusionDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NewsFusionDbContext>();
        optionsBuilder.UseSqlite("Data Source=newsfusion.db");

        return new NewsFusionDbContext(optionsBuilder.Options);
    }
}