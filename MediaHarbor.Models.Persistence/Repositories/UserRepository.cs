using MediaHarbor.Models.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MediaHarbor.Models.Persistence.Repositories;

public class UserRepository : BaseRepository<HarborUser>, IUserRepository
{
    public UserRepository(MediaHarborDbContext context) : 
        base(context.Users)
    {
    }

    public async Task<HarborUser?> GetByUsername(string username)
    {
        return await _db.FirstOrDefaultAsync(e => e.UserName == username);
    }
}