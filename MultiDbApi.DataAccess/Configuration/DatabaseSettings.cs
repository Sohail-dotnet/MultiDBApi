using MultiDbApi.DataAccess.Enums;

namespace MultiDbApi.DataAccess.Configuration;

public class DatabaseSettings
{
    public DatabaseProvider Provider { get; set; }
    public string SqlServerConnectionString { get; set; } = string.Empty;
    public string MySqlConnectionString { get; set; } = string.Empty;
}