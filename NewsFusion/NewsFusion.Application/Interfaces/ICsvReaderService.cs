namespace NewsFusion.Application.Interfaces;

public interface ICsvReaderService
{
    Task<List<Dictionary<string, string>>> ReadCsvAsync(Stream csvStream);
}