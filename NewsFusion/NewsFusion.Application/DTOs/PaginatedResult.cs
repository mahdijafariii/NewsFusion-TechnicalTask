namespace NewsFusion.Application.DTOs;

public record PaginatedResult<T>(
    int Count,
    List<T> Results
);