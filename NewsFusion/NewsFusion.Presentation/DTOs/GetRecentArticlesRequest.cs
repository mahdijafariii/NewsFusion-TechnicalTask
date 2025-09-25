namespace NewsFusion.DTOs;

public class GetRecentArticlesRequest
{
    public int Days { get; set; } = 1;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}