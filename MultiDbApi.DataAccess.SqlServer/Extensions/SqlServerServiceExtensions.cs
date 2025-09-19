using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MultiDbApi.Core.Interfaces;
using MultiDbApi.DataAccess.Common.UnitOfWork;
using MultiDbApi.DataAccess.SqlServer.Context;

namespace MultiDbApi.DataAccess.SqlServer.Extensions;

public static class SqlServerServiceExtensions
{
    public static IServiceCollection AddSqlServerDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SqlServerDbContext>(options =>
            options.UseSqlServer(connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly("MultiDbApi.DataAccess.SqlServer")));

        services.AddScoped<MultiDbApi.DataAccess.Common.Context.BaseApplicationDbContext, SqlServerDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>(provider => 
            new UnitOfWork(provider.GetRequiredService<SqlServerDbContext>()));

        return services;
    }
}