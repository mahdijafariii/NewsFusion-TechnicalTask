using Microsoft.EntityFrameworkCore;
using NewsFusion.Domain;

namespace NewsFusion.Infrastructure.Repository.ReporterRepository;

public class ReporterRepository : IReporterRepository
{
    private readonly NewsFusionDbContext _db;

    public ReporterRepository(NewsFusionDbContext db)
    {
        _db = db;
    }
    public async Task<Reporter?> GetByFullNameAsync(string firstName, string lastName)
    {
        return await _db.Reporters
            .FirstOrDefaultAsync(r => r.FirstName == firstName && r.LastName == lastName);
    }
    
    public async Task<IEnumerable<(Reporter Reporter, int ArticleCount)>> GetTopReportersAsync(
        DateTime fromDate,
        int top = 5,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Articles
            .AsNoTracking()
            .Where(a => a.PublishDate >= fromDate)
            .GroupBy(a => a.Reporter)
            .Select(g => new { Reporter = g.Key, ArticleCount = g.Count() })
            .OrderByDescending(x => x.ArticleCount)
            .Take(top);

        var result = await query.ToListAsync(cancellationToken);

        return result.Select(x => (x.Reporter, x.ArticleCount));
    }

    public async Task AddAsync(Reporter reporter)
    {
        await _db.Reporters.AddAsync(reporter);
    }
}