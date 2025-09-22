using AutoMapper;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

namespace NewsFusion.Application.Features.Article.Read.GetRecentArticles;

public class GetRecentArticles : IGetRecentArticles
{
    private readonly IArticleRepository _repository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;


    public GetRecentArticles(IArticleRepository repository, IMapper mapper, ICacheService cache)
    {
        _repository = repository;
        _mapper = mapper;
        _cache = cache;
    }
    public async Task<PaginatedResult<ArticleDto>> GetRecentArticlesAsync(
        int days, 
        int pageNumber, 
        int pageSize, 
        CancellationToken cancellationToken = default)
    {
        string cacheKey = $"RecentArticles_{days}_Page{pageNumber}_Size{pageSize}";
        var cachedResult = await _cache.GetAsync<PaginatedResult<ArticleDto>>(cacheKey);
        if (cachedResult != null)
        {
            return cachedResult;
        }
        var (articles, totalCount) = await _repository.GetRecentArticlesAsync(days, pageNumber, pageSize, cancellationToken);
        var mapped = _mapper.Map<List<ArticleDto>>(articles);
        var result = new PaginatedResult<ArticleDto>(totalCount, mapped);
        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(30));
        return result;
    }
}