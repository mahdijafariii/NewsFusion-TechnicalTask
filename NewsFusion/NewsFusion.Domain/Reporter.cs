using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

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
    public string? ExtraFieldsJson { get; set; } = "{}";
    [NotMapped]
    public Dictionary<string, object> ExtraFields
    {
        get => JsonSerializer.Deserialize<Dictionary<string, object>>(ExtraFieldsJson) ?? new();
        set => ExtraFieldsJson = JsonSerializer.Serialize(value);
    }

    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
