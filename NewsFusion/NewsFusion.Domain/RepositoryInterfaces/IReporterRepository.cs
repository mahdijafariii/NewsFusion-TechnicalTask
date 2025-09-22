using NewsFusion.Domain;

namespace NewsFusion.Infrastructure.Repository.ReporterRepository;

public interface IReporterRepository
{
    
    Task<IEnumerable<(Reporter Reporter, int ArticleCount)>> GetTopReportersAsync(
        DateTime fromDate,
        int top = 5,
        CancellationToken cancellationToken = default);
    Task<Reporter?> GetByFullNameAsync(string firstName, string lastName);
    Task AddAsync(Reporter reporter);
}