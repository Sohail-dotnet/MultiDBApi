using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using MultiDbApi.DataAccess.Enums;

namespace MultiDbApi.DataAccess.Context;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        // Build configuration - try multiple paths
        var basePath = Directory.GetCurrentDirectory();
        var webApiPath = Path.GetFullPath(Path.Combine(basePath, "..", "MultiDbApi.WebApi"));
        var settingsPath = Path.Combine(webApiPath, "appsettings.json");
        
        if (!File.Exists(settingsPath))
        {
            // If running from solution root
            webApiPath = Path.Combine(basePath, "MultiDbApi.WebApi");
            settingsPath = Path.Combine(webApiPath, "appsettings.json");
        }
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(webApiPath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var provider = configuration["DatabaseSettings:Provider"];
        
        if (provider == "MySql")
        {
            var connectionString = configuration["DatabaseSettings:MySqlConnectionString"];
            // Use a fixed server version for design time to avoid connection during migration generation
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 21));
            optionsBuilder.UseMySql(connectionString, serverVersion);
        }
        else
        {
            var connectionString = configuration["DatabaseSettings:SqlServerConnectionString"];
            optionsBuilder.UseSqlServer(connectionString);
        }

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}