namespace MediaHarbor.Models.Persistence.Abstractions;

public interface IRepository<T> 
    where T : class, IPersistenceEntity
{
    Task Add(T entity);

    Task<T?> GetById(Guid id);
    
    void Remove(T entity);

    Task RemoveById(Guid id);
}