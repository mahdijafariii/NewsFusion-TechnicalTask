using NewsFusion.Domain;

namespace NewsFusion.Application.Mappers;

public interface ICsvToArticleMapper
{
    (Article article, Reporter reporter) Map(Dictionary<string, string> record);
}