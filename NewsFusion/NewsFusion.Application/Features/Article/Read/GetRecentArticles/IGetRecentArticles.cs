using NewsFusion.Application.DTOs;

namespace NewsFusion.Application.Features.Article.Read.GetRecentArticles;

public interface IGetRecentArticles
{
    Task<PaginatedResult<ArticleDto>> GetRecentArticlesAsync(int days, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);
}