using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class FailReasonRepository : GenericDbRepository<FailReason>
{
    private const string InsertQuery = @"
        INSERT INTO fail_reason 
        (name, is_global, is_unremovable, is_unchangeable, is_stats_ignored, is_session, is_test) 
        VALUES (@name,@is_global,@is_unremovable,@is_unchangeable,@is_stats_ignored,@is_session,@is_test)";
    private const string UpdateQuery = @"
        UPDATE fail_reason SET 
        name=@name, is_global=@is_global, is_unremovable=@is_unremovable, 
        is_unchangeable=@is_unchangeable, is_stats_ignored=@is_stats_ignored, 
        is_session=@is_session, is_test=@is_test WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM fail_reason WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM fail_reason WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM fail_reason";

    public override void Create(FailReason entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@is_global", entity.IsGlobal);
        cmd.Parameters.AddWithValue("@is_unremovable", entity.IsUnremovable);
        cmd.Parameters.AddWithValue("@is_unchangeable", entity.IsUnchangeable);
        cmd.Parameters.AddWithValue("@is_stats_ignored", entity.IsStatsIgnored);
        cmd.Parameters.AddWithValue("@is_session", entity.IsSession);
        cmd.Parameters.AddWithValue("@is_test", entity.IsTest);
        cmd.ExecuteNonQuery();
    }

    public override FailReason? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<FailReason> GetAll()
    {
        var list = new List<FailReason>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(FailReason entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@is_global", entity.IsGlobal);
        cmd.Parameters.AddWithValue("@is_unremovable", entity.IsUnremovable);
        cmd.Parameters.AddWithValue("@is_unchangeable", entity.IsUnchangeable);
        cmd.Parameters.AddWithValue("@is_stats_ignored", entity.IsStatsIgnored);
        cmd.Parameters.AddWithValue("@is_session", entity.IsSession);
        cmd.Parameters.AddWithValue("@is_test", entity.IsTest);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override FailReason Map(IDataReader reader)
    {
        return new FailReason
        {
            Id = Convert.ToInt64(reader["id"]),
            Name = reader["name"].ToString() ?? string.Empty,
            IsGlobal = Convert.ToBoolean(reader["is_global"]),
            IsUnremovable = Convert.ToBoolean(reader["is_unremovable"]),
            IsUnchangeable = Convert.ToBoolean(reader["is_unchangeable"]),
            IsStatsIgnored = Convert.ToBoolean(reader["is_stats_ignored"]),
            IsSession = Convert.ToBoolean(reader["is_session"]),
            IsTest = Convert.ToBoolean(reader["is_test"])
        };
    }
}