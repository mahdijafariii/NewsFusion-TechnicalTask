using Microsoft.AspNetCore.Mvc;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;
using NewsFusion.DTOs;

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
        [FromQuery] GetTopReportersRequest request,
        CancellationToken cancellationToken = default)
    {
        var reporters = await _getTopReporters.ExecuteAsync(
            request.FromDate, request.Top, cancellationToken);

        return Ok(reporters);
    }

}