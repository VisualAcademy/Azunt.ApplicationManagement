using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Azunt.ApplicationManagement;

public static class ApplicationServicesRegistrationExtensions
{
    public static IServiceCollection AddApplicationManagement(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<ApplicationDbContextFactory>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IApplicationRepositoryBase, ApplicationRepository>();

        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        }

        return services;
    }

    public static IServiceCollection AddApplicationManagement(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddSingleton<ApplicationDbContextFactory>();
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IApplicationRepository>(sp => new ApplicationRepository(
            sp.GetRequiredService<ApplicationDbContextFactory>(),
            sp.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>(),
            connectionString));
        services.AddScoped<IApplicationRepositoryBase>(sp => (IApplicationRepositoryBase)sp.GetRequiredService<IApplicationRepository>());

        return services;
    }
}
