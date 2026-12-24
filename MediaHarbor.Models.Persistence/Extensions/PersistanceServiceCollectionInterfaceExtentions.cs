using MediaHarbor.Models.Persistence.Config;
using MediaHarbor.Models.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediaHarbor.Models.Persistence.Extensions;

public static class PersistenceServiceCollectionInterfaceExtensions
{
    public static IServiceCollection AddMediaHarborDatabaseServices(this IServiceCollection services)
    {
        services.AddDbContext<MediaHarborDbContext>((sp, builder) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();

            MediaHarborDbContextConfigurator.ConfigureDbContext(builder, config.GetConnectionString("Database"));
        });

        services.AddIdentity<HarborUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<MediaHarborDbContext>()
            .AddDefaultTokenProviders();
        
        return services;
    }
}