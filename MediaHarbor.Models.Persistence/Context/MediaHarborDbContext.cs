using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaHarbor.Models.Persistence.Context;

public class MediaHarborDbContext : 
    IdentityDbContext<HarborUser, IdentityRole<Guid>, Guid>
{
    public MediaHarborDbContext(DbContextOptions options) :
        base(options)
    {
    }
}