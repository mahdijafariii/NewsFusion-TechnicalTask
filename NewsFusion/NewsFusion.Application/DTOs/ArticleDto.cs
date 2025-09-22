namespace NewsFusion.Application.DTOs;

public record ArticleDto(
    long Id,
    string Title,
    string Content,
    DateTime PublishedAt,
    long ReporterId
);