using NewsFusion.Infrastructure.Repository.ArticleRepository;
namespace NewsFusion.Application.Features.Article.Write.AddBulkArticle;

public class AddBulkArticlesService : IAddBulkArticlesService
{
    private readonly IArticleRepository _repository;

    public AddBulkArticlesService(IArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task AddArticlesAsync(IEnumerable<Domain.Article> articles)
    {
        await _repository.AddRangeAsync(articles);
    }
}