namespace NewsFusion.DTOs;

public class GetArticlesByCountryAndDateRequest
{
    public string Country { get; set; }
    public DateTime? Date { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}