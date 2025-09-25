namespace NewsFusion.DTOs;

public class GetTopReportersRequest
{
    public DateTime? FromDate { get; set; }
    public int Top { get; set; } = 5;
}