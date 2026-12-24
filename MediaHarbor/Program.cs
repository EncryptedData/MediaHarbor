using Autofac;
using Autofac.Extensions.DependencyInjection;
using MediaHarbor.Models.Persistence.Context;
using MediaHarbor.Models.Persistence.Extensions;
using Serilog;
using Serilog.Events;

namespace MediaHarbor;

public class Program
{
    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);
            ConfigureHost(builder.Host);
            ConfigureServices(builder.Services, builder.Configuration);

            var app = builder.Build();
            ConfigureApplication(app);

            await app.RunAsync();
        }
        catch (Exception e)
        {
            Log.Fatal(e, "MediaHarbor encountered an unhandled exception...");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static void ConfigureHost(IHostBuilder host)
    {
        host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

        host.ConfigureContainer<ContainerBuilder>(cb => cb.RegisterModule<MediaHarborModule>());
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((sp, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext()
            .WriteTo.Console());
        
        services.AddControllers()
            .AddNewtonsoftJson();

        services.AddMediaHarborDatabaseServices();
    }

    private static void ConfigureApplication(WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGroup("/api/v1/auth")
            .MapIdentityApi<HarborUser>();
        
        app.UseSerilogRequestLogging();
        
        app.MapControllers();
        app.UseRouting();
    }
}