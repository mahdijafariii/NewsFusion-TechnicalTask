namespace NewsFusion.DTOs;

public class GetArticlesOrderedByDateRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}