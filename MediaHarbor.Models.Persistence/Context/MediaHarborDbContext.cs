using Microsoft.EntityFrameworkCore;

namespace MediaHarbor.Models.Persistence.Context;

public class MediaHarborDbContext : DbContext
{
    public MediaHarborDbContext(DbContextOptions options) :
        base(options)
    {
    }
}