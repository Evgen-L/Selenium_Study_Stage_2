using MySql.Data.MySqlClient;
using TestJsonPlaceholderApiProject.Core;

namespace TestDbJournalProject.Core;

/// <summary>
/// Вынести параметры строки в конфиг 
/// </summary>
public static class DatabaseProvider
{
    private const string ConnectionString = "Server=localhost;Database=union_reporting;Uid=root;Pwd=MySQL;";

    public static MySqlConnection CreateConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}