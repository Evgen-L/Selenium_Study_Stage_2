using MySql.Data.MySqlClient;
using TestJsonPlaceholderApiProject.Core;

namespace TestDbJournalProject.Core;

/// <summary>
/// Вынести параметры строки в конфиг 
/// </summary>
public class DatabaseProvider : Singleton<DatabaseProvider>
{
    private readonly string ConnectionString = "Server=localhost;Database=union_reporting;Uid=root;Pwd=MySQL;";
    private MySqlConnection connection;
    
    public MySqlConnection GetConnection()
    {
        if (connection == null)
        {
            connection = new MySqlConnection(ConnectionString);
        }

        return connection;
    }
    
    public void OpenConnection()
    {
        if (GetConnection().State != System.Data.ConnectionState.Open)
            connection.Open();
    }
    
    public void CloseConnection()
    {
        if (GetConnection().State != System.Data.ConnectionState.Closed)
            connection.Close();
    }
}