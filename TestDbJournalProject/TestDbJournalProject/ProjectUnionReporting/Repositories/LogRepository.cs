using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class LogRepository : GenericDbRepository<Log>
{
    private const string InsertQuery = "INSERT INTO log (content, is_exception, test_id) VALUES (@content,@is_exception,@test_id)";
    private const string UpdateQuery = "UPDATE log SET content=@content, is_exception=@is_exception, test_id=@test_id WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM log WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM log WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM log";

    public override void Create(Log entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@content", entity.Content);
        cmd.Parameters.AddWithValue("@is_exception", entity.IsException);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.ExecuteNonQuery();
    }

    public override Log? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Log> GetAll()
    {
        var list = new List<Log>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(Log entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@content", entity.Content);
        cmd.Parameters.AddWithValue("@is_exception", entity.IsException);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override Log Map(IDataReader reader)
    {
        return new Log
        {
            Id = Convert.ToInt64(reader["id"]),
            Content = reader["content"].ToString() ?? string.Empty,
            IsException = Convert.ToBoolean(reader["is_exception"]),
            TestId = Convert.ToInt64(reader["test_id"])
        };
    }
}