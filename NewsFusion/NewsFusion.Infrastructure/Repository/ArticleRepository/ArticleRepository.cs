using Microsoft.EntityFrameworkCore;
using NewsFusion.Domain;



namespace NewsFusion.Infrastructure.Repository.ArticleRepository;

public class ArticleRepository : IArticleRepository
{
    private readonly NewsFusionDbContext _context;

    public ArticleRepository(NewsFusionDbContext context)
    {
        _context = context;
    }
    
    public async Task<(IEnumerable<Article> Articles, int TotalCount)> 
        GetAllOrderedByDateAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Articles.Include(x=>x.Reporter)
            .OrderByDescending(a => a.PublishDate);

        var totalCount = await query.CountAsync(cancellationToken);

        var articles = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (articles, totalCount);
    }
    
    public async Task<(List<Article>, int)> GetRecentArticlesAsync(int days, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var fromDate = DateTime.UtcNow.AddDays(-days);

        var query = _context.Articles.Include(x=>x.Reporter)
            .Where(a => a.PublishDate >= fromDate);

        var totalCount = await query.CountAsync(cancellationToken);
        var articles = await query
            .OrderByDescending(a => a.PublishDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);


        return (articles, totalCount);
    }
    
    public async Task<(IEnumerable<Article> Articles, int TotalCount)> GetByCountryAndDateAsync(
        string? country, DateTime? date, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        IQueryable<Article> query = _context.Articles.Include(x=>x.Reporter);

        if (!string.IsNullOrWhiteSpace(country))
        {
            query = query.Where(a =>
                EF.Functions.Like(
                    a.ExtraFieldsJson, $"%\"Country\":\"{country}\"%")
            );
        }

        if (date.HasValue)
        {
            var targetDate = date.Value.Date;
            query = query.Where(a => a.PublishDate != null && a.PublishDate.Value.Date == targetDate);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var articles = await query
            .OrderByDescending(a => a.PublishDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (articles, totalCount);
    }



    public async Task AddAsync(Article article)
    {
        await _context.Articles.AddAsync(article); 
    }

    public async Task AddRangeAsync(IEnumerable<Article> articles)
    {
        await _context.Articles.AddRangeAsync(articles); 
    }

    public async Task<IEnumerable<Article>> GetAllAsync()
    {
        return await _context.Articles.ToListAsync();
    }
}