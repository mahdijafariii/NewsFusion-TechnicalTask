namespace NewsFusion.Domain;

public class Reporter
{
    public int ReporterId { get; set; }  
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Bio { get; set; }
    public DateTime? HireDate { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
