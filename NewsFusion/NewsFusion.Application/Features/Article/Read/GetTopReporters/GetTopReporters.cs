using AutoMapper;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ReporterRepository;

namespace NewsFusion.Application.Features.Article.Read.GetTopReporters;

public class GetTopReporters : IGetTopReporters
{
    private readonly IReporterRepository _repository;
    private readonly ICacheService _cache;
    private readonly IMapper _mapper;



    public GetTopReporters(IReporterRepository repository, ICacheService cache, IMapper mapper)
    {
        _repository = repository;
        _cache = cache;
        _mapper = mapper;
    }

    public async Task<List<TopReporterDto>> ExecuteAsync(
        DateTime? fromDate = null, 
        int top = 5,
        CancellationToken cancellationToken = default)
    {
        var effectiveFromDate = fromDate ?? DateTime.UtcNow.AddYears(-1);
        string cacheKey = $"TopReporters_{effectiveFromDate:yyyyMMdd}_Top{top}";
        var cachedResult = await _cache.GetAsync<List<TopReporterDto>>(cacheKey);
        if (cachedResult != null)
        {
            return cachedResult;
        }
        var topReporters = await _repository.GetTopReportersAsync(effectiveFromDate, top, cancellationToken);
        var result = topReporters.Select(x => new TopReporterDto
        {
            FirstName = x.Reporter.FirstName,
            LastName = x.Reporter.LastName,
            ArticleCount = x.ArticleCount
        }).ToList();        
        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5));
        return result;
    }


}