using NewsFusion.Application.DTOs;

namespace NewsFusion.Application.Features.Article.Read;
using Domain;
public interface IGetArticlesOrderedByDate
{
    Task<PaginatedResult<ArticleDto>> GetArticlesOrderedByDateAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);
}