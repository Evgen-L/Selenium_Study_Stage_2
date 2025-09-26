using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class ApiKeyRepository : GenericDbRepository<ApiKey>
{
    private const string InsertQuery = "INSERT INTO api_key (key, key_info) VALUES (@key, @key_info)";
    private const string UpdateQuery = "UPDATE api_key SET key=@key, key_info=@key_info WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM api_key WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM api_key WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM api_key";

    public override void Create(ApiKey entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@key", entity.Key);
        cmd.Parameters.AddWithValue("@key_info", entity.KeyInfo);
        cmd.ExecuteNonQuery();
    }

    public override ApiKey? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<ApiKey> GetAll()
    {
        var list = new List<ApiKey>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public override void Update(ApiKey entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@key", entity.Key);
        cmd.Parameters.AddWithValue("@key_info", entity.KeyInfo);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override ApiKey Map(IDataReader reader)
    {
        return new ApiKey
        {
            Id = Convert.ToInt64(reader["id"]),
            Key = reader["key"].ToString() ?? string.Empty,
            KeyInfo = reader["key_info"].ToString() ?? string.Empty
        };
    }
}