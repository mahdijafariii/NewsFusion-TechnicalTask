using NewsFusion.Application.Features.Article;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using NewsFusion.Domain;
public class AddArticleService : IAddArticleService
{
    private readonly IArticleRepository _repository;

    public AddArticleService(IArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task AddArticleAsync(Article article)
    {
        await _repository.AddAsync(article);
    }
}