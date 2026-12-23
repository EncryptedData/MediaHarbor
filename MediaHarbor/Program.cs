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

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((sp, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext()
            .WriteTo.Console());
        
        services.AddControllers()
            .AddNewtonsoftJson();
    }

    private static void ConfigureApplication(WebApplication app)
    {
        app.UseSerilogRequestLogging();
        
        app.MapControllers();
        app.UseRouting();
    }
}