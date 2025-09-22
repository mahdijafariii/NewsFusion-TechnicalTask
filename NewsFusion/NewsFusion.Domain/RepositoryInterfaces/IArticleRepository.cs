using System.Linq.Expressions;
using NewsFusion.Domain;

namespace NewsFusion.Infrastructure.Repository.ArticleRepository;

public interface IArticleRepository
{
    Task<(IEnumerable<Article> Articles, int TotalCount)> 
        GetAllOrderedByDateAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(List<Article>, int)> GetRecentArticlesAsync(int days, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);
    Task<(IEnumerable<Article> Articles, int TotalCount)> GetByCountryAndDateAsync(
        string? country, DateTime? date, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task AddAsync(Article article);
    Task AddRangeAsync(IEnumerable<Article> articles);
    Task<IEnumerable<Article>> GetAllAsync();
}