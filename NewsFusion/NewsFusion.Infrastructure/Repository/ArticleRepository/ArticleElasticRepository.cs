using NewsFusion.Domain;

namespace NewsFusion.Infrastructure.Repository.ArticleRepository;
/*
public class ArticleElasticRepository
{
    private readonly IElasticClient _elasticClient;

    public ArticleElasticRepository(IElasticClient elasticClient)
    {
        _elasticClient = elasticClient;
    }

    private const string IndexName = "articles";

    public async Task<(IEnumerable<Article> Articles, int TotalCount)> GetAllOrderedByDateAsync(
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var searchResponse = await _elasticClient.SearchAsync<Article>(s => s
                .Index(IndexName)
                .Sort(ss => ss.Descending(a => a.PublishDate))
                .From((pageNumber - 1) * pageSize)
                .Size(pageSize),
            cancellationToken);

        return (searchResponse.Documents, (int)searchResponse.Total);
    }
}
*/