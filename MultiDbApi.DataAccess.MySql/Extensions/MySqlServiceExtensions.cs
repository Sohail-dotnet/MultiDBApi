using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.DataAccess.Common.UnitOfWork;
using MultiDbApi.DataAccess.MySql.Context;

namespace MultiDbApi.DataAccess.MySql.Extensions;

public static class MySqlServiceExtensions
{
    public static IServiceCollection AddMySqlDataAccess(this IServiceCollection services, string connectionString)
    {
        var serverVersion = ServerVersion.AutoDetect(connectionString);
        
        services.AddDbContext<MySqlDbContext>(options =>
            options.UseMySql(connectionString, serverVersion,
                mysqlOptions => mysqlOptions.MigrationsAssembly("MultiDbApi.DataAccess.MySql")));

        services.AddScoped<MultiDbApi.DataAccess.Common.Context.BaseApplicationDbContext, MySqlDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>(provider => 
            new UnitOfWork(provider.GetRequiredService<MySqlDbContext>()));

        return services;
    }
}