using NewsFusion.Application.DTOs;

namespace NewsFusion.Application.Features.Article.Read.GetTopReporters;

public interface IGetTopReporters
{
    Task<List<TopReporterDto>> ExecuteAsync(
        DateTime? fromDate,
        int top = 5,
        CancellationToken cancellationToken = default);
}