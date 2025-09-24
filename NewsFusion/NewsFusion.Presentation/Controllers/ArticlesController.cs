using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read;
using NewsFusion.Application.Features.Article.Read.GetRecentArticles;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;
using NewsFusion.Application.Interfaces;
using NewsFusion.Application.Resources;
using NewsFusion.Application.Services;
using NewsFusion.DTOs;

namespace NewsFusion;

[ApiController]
[Route("api/articles")]
public class ArticlesController : ControllerBase
{
    private readonly IStringLocalizer<OutputMessages> _localizer;
    private readonly IGetArticlesOrderedByDate _getArticlesService;
    private readonly IGetRecentArticles _getRecentArticles;
    private readonly IGetArticlesByCountryAndDate _getArticlesByCountryAndDate;
    private readonly IImportArticlesService _importArticlesService;


    public ArticlesController(IGetArticlesOrderedByDate getArticlesService, IGetRecentArticles getRecentArticles,
        IGetArticlesByCountryAndDate getArticlesByCountryAndDate, IImportArticlesService importArticlesService,
        IStringLocalizer<OutputMessages> localizer)
    {
        _getArticlesService = getArticlesService;
        _getRecentArticles = getRecentArticles;
        _getArticlesByCountryAndDate = getArticlesByCountryAndDate;
        _importArticlesService = importArticlesService;
        _localizer = localizer;
    }

    [HttpGet("ordered-by-date")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetOrderedByDate(
        [FromQuery] GetArticlesOrderedByDateRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _getArticlesService.GetArticlesOrderedByDateAsync(
            request.PageNumber, request.PageSize, cancellationToken);

        return Ok(result);
    }

    [HttpGet("recent")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetRecentArticles(
        [FromQuery] GetRecentArticlesRequest request,
        CancellationToken cancellationToken = default)
    {
        var articles = await _getRecentArticles.GetRecentArticlesAsync(
            request.Days, request.PageNumber, request.PageSize, cancellationToken);

        return Ok(articles);
    }

    [HttpGet("by-country-date")]
    public async Task<ActionResult<PaginatedResult<ArticleDto>>> GetByCountryAndDate(
        [FromQuery] GetArticlesByCountryAndDateRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _getArticlesByCountryAndDate.GetArticlesByCountryAndDateAsync(
            request.Country, request.Date, request.PageNumber, request.PageSize, cancellationToken);

        return Ok(result);
    }


    [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
    [HttpPost]
    public async Task<IActionResult> ImportArticles([FromForm] ImportArticlesFormDto articlesForm)
    {
        if (articlesForm.File == null || articlesForm.File.Length == 0)
        {
            return BadRequest(_localizer["FileRequired"].Value);
        }

        await using var stream = articlesForm.File.OpenReadStream();
        await _importArticlesService.ImportArticlesAsync(stream);

        return Ok(new { Message = _localizer["ArticlesImportedSuccess"].Value });
    }
}