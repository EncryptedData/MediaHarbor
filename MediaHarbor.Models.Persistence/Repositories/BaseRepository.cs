using MediaHarbor.Models.Persistence.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace MediaHarbor.Models.Persistence.Repositories;

public abstract class BaseRepository<T> : IRepository<T>
    where T : class, IPersistenceEntity
{
    protected DbSet<T> _db;

    protected BaseRepository(DbSet<T> db)
    {
        _db = db;
    }
    
    public async Task Add(T entity)
    {
        await _db.AddAsync(entity);
    }

    public async Task<T?> GetById(Guid id)
    {
        return await _db.FirstOrDefaultAsync(e => e.Id == id);
    }

    public void Remove(T entity)
    {
        _db.Remove(entity);
    }

    public async Task RemoveById(Guid id)
    {
        T? entity = await GetById(id);

        if (entity is not null)
        {
            Remove(entity);
        }
    }
}