namespace NewsFusion.Application.Features.Article;
using Domain;

public interface IAddArticleService
{
    Task AddArticleAsync(Article article);
}