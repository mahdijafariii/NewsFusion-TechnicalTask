namespace NewsFusion.Infrastructure.Repository.UnitOfWork;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
    Task<int> CommitAsync();
    Task BeginTransactionAsync();
    Task RollbackAsync();
}