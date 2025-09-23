using System.Globalization;
using CsvHelper;
using NewsFusion.Application.Interfaces;

namespace NewsFusion.Application.Services;

public class CsvReaderService : ICsvReaderService
{
    public async Task<List<Dictionary<string, string>>> ReadCsvAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = csv.GetRecords<dynamic>().ToList();
        var list = new List<Dictionary<string, string>>();

        foreach (IDictionary<string, object> record in records)
        {
            var dict = record.ToDictionary(k => k.Key, k => k.Value?.ToString() ?? "");
            list.Add(dict);
        }

        return list;
    }
}