namespace NewsFusion.Infrastructure.Repository.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly NewsFusionDbContext _context;
    public UnitOfWork(NewsFusionDbContext context)
    {
        _context = context;
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    
    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task<int> CommitAsync()
    {
        await _context.Database.CurrentTransaction?.CommitAsync();
        return await _context.SaveChangesAsync();
    }

    public async Task RollbackAsync()
    {
        if (_context.Database.CurrentTransaction != null)
            await _context.Database.CurrentTransaction.RollbackAsync();
    }
}