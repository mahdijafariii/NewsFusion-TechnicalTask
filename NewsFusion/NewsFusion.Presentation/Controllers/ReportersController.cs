using Microsoft.AspNetCore.Mvc;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;

namespace NewsFusion;

[ApiController]
[Route("api/reporters")]
public class ReportersController : ControllerBase
{
    private readonly IGetTopReporters _getTopReporters;

    public ReportersController(IGetTopReporters getTopReporters)
    {
        _getTopReporters = getTopReporters;
    }


    [HttpGet("top")]
    public async Task<ActionResult<List<TopReporterDto>>> GetTopReporters(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] int top = 5,
        CancellationToken cancellationToken = default)
    {
        var reporters = await _getTopReporters.ExecuteAsync(fromDate, top, cancellationToken);
        return Ok(reporters);
    }

}