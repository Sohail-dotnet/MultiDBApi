using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MultiDbApi.DataAccess.MySql.Context;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MySqlDbContext>
{
    public MySqlDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MySqlDbContext>();
        
        // Use a connection string for design time
        var connectionString = "Server=localhost;Port=3306;Database=MultiDbApiDB;User=root;Password=1026;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 21));
        optionsBuilder.UseMySql(connectionString, serverVersion);

        return new MySqlDbContext(optionsBuilder.Options);
    }
}