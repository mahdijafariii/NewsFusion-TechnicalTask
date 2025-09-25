using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewsFusion.Infrastructure;
using System;
using System.Linq;

namespace NewsFusion.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<NewsFusionDbContext>) ||
                                d.ServiceType == typeof(NewsFusionDbContext))
                    .ToList();
                foreach (var descriptor in descriptors)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<NewsFusionDbContext>(options => { options.UseSqlite(_connection); });

                services.AddLocalization(options => options.ResourcesPath = "Resources");

                using var scope = services.BuildServiceProvider().CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<NewsFusionDbContext>();

                db.Database.EnsureCreated();

                db.Reporters.AddRange(
                    new Domain.Reporter
                    {
                        ReporterId = 1,
                        FirstName = "John",
                        LastName = "Doe",
                        HireDate = DateTime.UtcNow.AddYears(-1),
                        Email = "john.doe@example.com"
                    },
                    new Domain.Reporter
                    {
                        ReporterId = 2,
                        FirstName = "Alice",
                        LastName = "Smith",
                        HireDate = DateTime.UtcNow.AddYears(-2),
                        Email = "alice.smith@example.com"
                    }
                );
                db.SaveChanges();

                db.Articles.AddRange(
                    new Domain.Article
                    {
                        Title = "Old News",
                        PublishDate = DateTime.UtcNow.AddDays(-30),
                        ReporterId = 1,
                        ExtraFields = new Dictionary<string, object> { { "country", "Germany" } }
                    },
                    new Domain.Article
                    {
                        Title = "Fresh News",
                        PublishDate = new DateTime(2025,09,25),
                        ReporterId = 1,
                        ExtraFields = new Dictionary<string, object> { { "country", "USA" } }
                    },
                    new Domain.Article
                    {
                        Title = "Alice’s Report",
                        PublishDate = DateTime.UtcNow.AddDays(-5),
                        ReporterId = 2,
                        ExtraFields = new Dictionary<string, object> { { "country", "France" } }
                    },
                    new Domain.Article
                    {
                        Title = "Alice’s Big Story",
                        PublishDate = DateTime.UtcNow.AddDays(-1),
                        ReporterId = 2,
                        ExtraFields = new Dictionary<string, object> { { "country", "USA" } }
                    }
                );
                db.SaveChanges();
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }
    }
}