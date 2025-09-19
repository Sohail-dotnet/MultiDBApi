using MultiDbApi.DataAccess.SqlServer.Extensions;
using MultiDbApi.DataAccess.MySql.Extensions;
using MultiDbApi.WebApi.Configuration;

namespace MultiDbApi.WebApi.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() 
            ?? throw new InvalidOperationException("Database settings not configured");

        services.AddSingleton(databaseSettings);

        switch (databaseSettings.Provider.ToLower())
        {
            case "sqlserver":
                services.AddSqlServerDataAccess(databaseSettings.SqlServerConnectionString);
                break;
            case "mysql":
                services.AddMySqlDataAccess(databaseSettings.MySqlConnectionString);
                break;
            default:
                throw new NotSupportedException($"Database provider {databaseSettings.Provider} is not supported. Use 'SqlServer' or 'MySql'");
        }

        return services;
    }

    public static IServiceCollection AddCustomCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        return services;
    }
}