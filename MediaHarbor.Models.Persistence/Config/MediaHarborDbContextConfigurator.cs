using Microsoft.EntityFrameworkCore;

namespace MediaHarbor.Models.Persistence.Config;

public static class MediaHarborDbContextConfigurator
{
    public static void ConfigureDbContext(DbContextOptionsBuilder options, string? connectionString = null)
    {
        options.UseNpgsql(connectionString);
    }
}