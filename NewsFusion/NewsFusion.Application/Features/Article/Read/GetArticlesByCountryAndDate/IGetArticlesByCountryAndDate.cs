using NewsFusion.Application.DTOs;

namespace NewsFusion.Application.Features.Article.Read;

public interface IGetArticlesByCountryAndDate
{
    Task<PaginatedResult<ArticleDto>> GetArticlesByCountryAndDateAsync(
        string country, DateTime? date, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}