namespace NewsFusion.Application.Features.Article;
using Domain;
public interface IAddBulkArticlesService
{
    Task AddArticlesAsync(IEnumerable<Article> articles);
}