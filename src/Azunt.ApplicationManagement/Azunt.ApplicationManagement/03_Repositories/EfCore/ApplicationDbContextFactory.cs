using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Azunt.ApplicationManagement;

public class ApplicationDbContextFactory
{
    private readonly IConfiguration? _configuration;

    public ApplicationDbContextFactory()
    {
    }

    public ApplicationDbContextFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public ApplicationDbContext CreateDbContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }

    public ApplicationDbContext CreateDbContext(DbContextOptions<ApplicationDbContext> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return new ApplicationDbContext(options);
    }

    public ApplicationDbContext CreateDbContext()
    {
        if (_configuration is null)
        {
            throw new InvalidOperationException("Configuration is not provided.");
        }

        string? connectionString = _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection is not configured.");
        }

        return CreateDbContext(connectionString);
    }
}
