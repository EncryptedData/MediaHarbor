using MediaHarbor.Models.Persistence.Repositories;

namespace MediaHarbor.Models.Persistence.Abstractions;

public interface IUnitOfWork : IAsyncDisposable
{
    IUserRepository UserRepository { get; }

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}