using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MultiDbApi.DataAccess.SqlServer.Context;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SqlServerDbContext>
{
    public SqlServerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SqlServerDbContext>();
        
        // Use a connection string for design time
        var connectionString = "Data Source=localhost;Initial Catalog=MultiDbApiDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        optionsBuilder.UseSqlServer(connectionString);

        return new SqlServerDbContext(optionsBuilder.Options);
    }
}