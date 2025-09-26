using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class DevInfoRepository : GenericDbRepository<DevInfo>
{
    private const string InsertQuery = "INSERT INTO dev_info (dev_time, test_id) VALUES (@dev_time, @test_id)";
    private const string UpdateQuery = "UPDATE dev_info SET dev_time=@dev_time, test_id=@test_id WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM dev_info WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM dev_info WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM dev_info";

    public override void Create(DevInfo entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@dev_time", entity.DevTime);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.ExecuteNonQuery();
    }

    public override DevInfo? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<DevInfo> GetAll()
    {
        var list = new List<DevInfo>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public override void Update(DevInfo entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@dev_time", entity.DevTime);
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

    protected override DevInfo Map(IDataReader reader)
    {
        return new DevInfo
        {
            Id = Convert.ToInt64(reader["id"]),
            DevTime = reader["dev_time"] == DBNull.Value ? 0.0 : Convert.ToDouble(reader["dev_time"]),
            TestId = Convert.ToInt64(reader["test_id"])
        };
    }
}