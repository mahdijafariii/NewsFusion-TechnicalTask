using AutoMapper;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

namespace NewsFusion.Application.Features.Article.Read;

public class GetArticlesByCountryAndDate : IGetArticlesByCountryAndDate
{
    private readonly IArticleRepository _repository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cache;


    public GetArticlesByCountryAndDate(IArticleRepository repository, IMapper mapper, ICacheService cache)
    {
        _repository = repository;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<PaginatedResult<ArticleDto>> GetArticlesByCountryAndDateAsync(
        string country,
        DateTime? date,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        string cacheKey = $"ArticlesByCountry_{country}_Date_{date:yyyyMMdd}_Page{pageNumber}_Size{pageSize}";
        var cachedResult = await _cache.GetAsync<PaginatedResult<ArticleDto>>(cacheKey);
        if (cachedResult != null)
        {
            return cachedResult;
        }
        var (articles, totalCount) = await _repository.GetByCountryAndDateAsync(country, date, pageNumber, pageSize, cancellationToken);
        var mapped = _mapper.Map<List<ArticleDto>>(articles);
        var result = new PaginatedResult<ArticleDto>(totalCount, mapped);
        await _cache.SetAsync(cacheKey, result, TimeSpan.FromDays(1));
        return result;
    }

}