using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace NewsFusion.Domain;

public class Article
{
    public int ArticleId { get; set; } 
    public string? Title { get; set; }
    public string? Summary { get; set; }
    public string? Content { get; set; }
    public DateTime? PublishDate { get; set; }
    public string? ExtraFieldsJson { get; set; } = "{}";
    
    public int ReporterId { get; set; }
    public Reporter Reporter { get; set; }
    
    [NotMapped]
    public Dictionary<string, object> ExtraFields
    {
        get => JsonSerializer.Deserialize<Dictionary<string, object>>(ExtraFieldsJson) ?? new();
        set => ExtraFieldsJson = JsonSerializer.Serialize(value);
    }
}
