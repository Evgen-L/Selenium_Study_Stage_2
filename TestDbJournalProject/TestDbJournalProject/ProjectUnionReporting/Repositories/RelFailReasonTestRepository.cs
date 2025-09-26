using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class RelFailReasonTestRepository : GenericDbRepository<RelFailReasonTest>
{
    private const string InsertQuery = @"
        INSERT INTO rel_fail_reason_test (fail_reason_id, test_id, comment) 
        VALUES (@fail_reason_id, @test_id, @comment)";
    private const string UpdateQuery = @"
        UPDATE rel_fail_reason_test SET fail_reason_id=@fail_reason_id, test_id=@test_id, comment=@comment 
        WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM rel_fail_reason_test WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM rel_fail_reason_test WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM rel_fail_reason_test";

    public override void Create(RelFailReasonTest entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@fail_reason_id", entity.FailReasonId);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.Parameters.AddWithValue("@comment", entity.Comment ?? string.Empty);
        cmd.ExecuteNonQuery();
    }

    public override RelFailReasonTest? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<RelFailReasonTest> GetAll()
    {
        var list = new List<RelFailReasonTest>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(RelFailReasonTest entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@fail_reason_id", entity.FailReasonId);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.Parameters.AddWithValue("@comment", entity.Comment ?? string.Empty);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override RelFailReasonTest Map(IDataReader reader)
    {
        return new RelFailReasonTest
        {
            Id = Convert.ToInt64(reader["id"]),
            FailReasonId = Convert.ToInt64(reader["fail_reason_id"]),
            TestId = Convert.ToInt64(reader["test_id"]),
            Comment = reader["comment"].ToString() ?? string.Empty
        };
    }
}