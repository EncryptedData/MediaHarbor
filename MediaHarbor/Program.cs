namespace MediaHarbor;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        ConfigureServices(builder.Services, builder.Configuration);
        
        var app = builder.Build();
        ConfigureApplication(app);

        await app.RunAsync();
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
    }

    private static void ConfigureApplication(WebApplication app)
    {
        app.MapControllers();
        app.UseRouting();
    }
}