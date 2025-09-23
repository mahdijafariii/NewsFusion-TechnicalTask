namespace NewsFusion.Application.DTOs;

public record ArticleDto
{
    public long? ArticleId { get; init; }
    public string? Title { get; init; }
    public string? Content { get; init; }
    public DateTime? PublishDate { get; init; }
    public long? ReporterId { get; init; }
    public string? ReporterFirstName { get; init; }
    public string? ReporterLastName { get; init; }
}
