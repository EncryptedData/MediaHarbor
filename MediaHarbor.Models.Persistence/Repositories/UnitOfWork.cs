using MediaHarbor.Models.Persistence.Abstractions;
using MediaHarbor.Models.Persistence.Context;

namespace MediaHarbor.Models.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private MediaHarborDbContext _context;

    public UnitOfWork(MediaHarborDbContext context)
    {
        _context = context;

        UserRepository = new UserRepository(_context);
    }
    
    public IUserRepository UserRepository { get; }
    
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}