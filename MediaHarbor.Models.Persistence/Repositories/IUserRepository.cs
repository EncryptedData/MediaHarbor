using MediaHarbor.Models.Persistence.Abstractions;
using MediaHarbor.Models.Persistence.Context;

namespace MediaHarbor.Models.Persistence.Repositories;

public interface IUserRepository : 
    IRepository<HarborUser>
{
    Task<HarborUser?> GetByUsername(string username);
}