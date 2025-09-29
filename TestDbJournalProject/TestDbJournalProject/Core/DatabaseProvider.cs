using MySql.Data.MySqlClient;
using TestJsonPlaceholderApiProject.Core;

namespace TestDbJournalProject.Core;

public static class DatabaseProvider
{
    public static MySqlConnection CreateConnection()
    {
        var connection = new MySqlConnection(GetConnection());
        connection.Open();
        return connection;
    }

    private static string GetConnection()
    {
        var dbInfo = ConfigManager.Instance.GetConfig().SessionSettings.DatabaseInfo;
        return string.Format(dbInfo.Connection);
    }
}