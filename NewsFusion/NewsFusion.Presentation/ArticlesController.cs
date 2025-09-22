using Microsoft.AspNetCore.Mvc;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read;
using NewsFusion.Application.Features.Article.Read.GetRecentArticles;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;

namespace NewsFusion;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IGetArticlesOrderedByDate _getArticlesService;
    private readonly IGetRecentArticles _getRecentArticles;
    private readonly IGetArticlesByCountryAndDate _getArticlesByCountryAndDate;
    private readonly IGetTopReporters _getTopReporters;




    public ArticlesController(IGetArticlesOrderedByDate getArticlesService, IGetRecentArticles getRecentArticles, IGetArticlesByCountryAndDate getArticlesByCountryAndDate, IGetTopReporters getTopReporters)
    {
        _getArticlesService = getArticlesService;
        _getRecentArticles = getRecentArticles;
        _getArticlesByCountryAndDate = getArticlesByCountryAndDate;
        _getTopReporters = getTopReporters;
    }

    [HttpGet("ordered-by-date")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetOrderedByDate(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _getArticlesService.GetArticlesOrderedByDateAsync(pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }
    
    
    [HttpGet("recent")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetRecentArticles(
        [FromQuery] int days = 1,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var articles = await _getRecentArticles.GetRecentArticlesAsync(days, pageNumber, pageSize, cancellationToken);
        return Ok(articles);
    }
    
    [HttpGet("by-country-date")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetByCountryAndDate(
        [FromQuery] string country,
        [FromQuery] DateTime date,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _getArticlesByCountryAndDate.GetArticlesByCountryAndDateAsync(
            country, date, pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }
    
    [HttpGet("top-reporters")]
    public async Task<ActionResult<List<TopReporterDto>>> GetTopReporters(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] int top = 5,
        CancellationToken cancellationToken = default)
    {
        var reporters = await _getTopReporters.ExecuteAsync(fromDate, top, cancellationToken);
        return Ok(reporters);
    }
    
}