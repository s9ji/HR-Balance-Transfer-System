namespace TransferBalanceHR.Models;

public enum SqlAuthMode
{
    SqlServer = 0,
    WindowsIntegrated = 1
}

public sealed class ConnectionSettings
{
    public string ServerName { get; set; } = string.Empty;
    public SqlAuthMode AuthMode { get; set; } = SqlAuthMode.SqlServer;
    public string Username { get; set; } = "sa";
    public string Password { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>
    /// Major SQL Server version detected at runtime (e.g., 10 = 2008/2008R2, 11 = 2012, 12 = 2014, 13 = 2016, 14 = 2017, 15 = 2019, 16 = 2022).
    /// </summary>
    public int ServerMajorVersion { get; set; }
    public string ServerVersionDisplay { get; set; } = string.Empty;

    public ConnectionSettings CloneWithDatabase(string databaseName)
    {
        return new ConnectionSettings
        {
            ServerName = ServerName,
            AuthMode = AuthMode,
            Username = Username,
            Password = Password,
            DatabaseName = databaseName,
            ServerMajorVersion = ServerMajorVersion,
            ServerVersionDisplay = ServerVersionDisplay
        };
    }
}
