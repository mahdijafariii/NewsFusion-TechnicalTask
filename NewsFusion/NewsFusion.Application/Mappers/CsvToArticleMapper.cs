using NewsFusion.Domain;

namespace NewsFusion.Application.Mappers;

public class CsvToArticleMapper : ICsvToArticleMapper
{
    public (Article article, Reporter reporter) Map(Dictionary<string, string> record)
    {
        string title = record.GetValueOrDefault("Title", "No Title");
        string summary = record.GetValueOrDefault("Summary", "");
        string content = record.GetValueOrDefault("Content", "");
        DateTime publishDate = DateTime.TryParse(record.GetValueOrDefault("PublishDate"), out var dt) ? dt : DateTime.MinValue;

        var article = new Article
        {
            Title = title,
            Summary = summary,
            Content = content,
            PublishDate = publishDate
        };

        var extra = record
            .Where(kv => !new[] { "Title", "Summary", "Content", "PublishDate", "Reporter" }.Contains(kv.Key))
            .ToDictionary(kv => kv.Key, kv => (object)kv.Value);

        article.ExtraFields = extra;

        string reporterFullName = record.GetValueOrDefault("Reporter", "Unknown Unknown");
        string[] names = reporterFullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var reporter = new Reporter
        {
            FirstName = names.Length > 0 ? names[0] : "Unknown",
            LastName = names.Length > 1 ? names[1] : "Unknown"
        };

        return (article, reporter);
    }
}