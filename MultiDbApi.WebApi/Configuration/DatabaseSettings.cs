namespace MultiDbApi.WebApi.Configuration;

public class DatabaseSettings
{
    public string Provider { get; set; } = string.Empty;
    public string SqlServerConnectionString { get; set; } = string.Empty;
    public string MySqlConnectionString { get; set; } = string.Empty;
}