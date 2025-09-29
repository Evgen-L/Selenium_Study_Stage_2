using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class TestRepository : GenericDbRepository<Test>
{
    private const string InsertQuery = @"INSERT INTO test (name, status_id, method_name, project_id, session_id, start_time, end_time, env, browser, author_id) 
                                        VALUES (@name, @status_id, @method_name, @project_id, @session_id, @start_time, @end_time, @env, @browser, @author_id)";

    private const string UpdateQuery = @"
        UPDATE test 
        SET name=@name, status_id=@status_id, method_name=@method_name, project_id=@project_id, session_id=@session_id,
            start_time=@start_time, end_time=@end_time, env=@env, browser=@browser, author_id=@author_id
        WHERE id=@id";

    private const string DeleteQuery = "DELETE FROM test WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM test WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM test";

    public override long Create(Test entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@status_id", entity.StatusId);
        cmd.Parameters.AddWithValue("@method_name", entity.MethodName);
        cmd.Parameters.AddWithValue("@project_id", entity.ProjectId);
        cmd.Parameters.AddWithValue("@session_id", entity.SessionId);
        cmd.Parameters.AddWithValue("@start_time", entity.StartTime);
        cmd.Parameters.AddWithValue("@end_time", entity.EndTime);
        cmd.Parameters.AddWithValue("@env", entity.Env);
        cmd.Parameters.AddWithValue("@browser", entity.Browser!);
        cmd.Parameters.AddWithValue("@author_id", entity.AuthorId);
        
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Test? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Test> GetAll()
    {
        var list = new List<Test>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(Test entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@status_id", entity.StatusId);
        cmd.Parameters.AddWithValue("@method_name", entity.MethodName);
        cmd.Parameters.AddWithValue("@project_id", entity.ProjectId);
        cmd.Parameters.AddWithValue("@session_id", entity.SessionId);
        cmd.Parameters.AddWithValue("@start_time", entity.StartTime);
        cmd.Parameters.AddWithValue("@end_time", entity.EndTime);
        cmd.Parameters.AddWithValue("@env", entity.Env);
        cmd.Parameters.AddWithValue("@browser", entity.Browser ?? string.Empty);
        cmd.Parameters.AddWithValue("@author_id", entity.AuthorId);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
    
    protected override Test Map(IDataReader reader)
    {
        return new Test
        {
            Id = Convert.ToInt64(reader["id"]),
            Name = reader["name"].ToString() ?? string.Empty,
            StatusId = reader["status_id"] as int?,
            MethodName = reader["method_name"].ToString() ?? string.Empty,
            ProjectId = Convert.ToInt64(reader["project_id"]),
            SessionId = Convert.ToInt64(reader["session_id"]),
            StartTime = reader["start_time"] as DateTime?,
            EndTime = reader["end_time"] as DateTime?,
            Env = reader["env"].ToString() ?? string.Empty,
            Browser = reader["browser"].ToString(),
            AuthorId = reader["author_id"] != DBNull.Value ? Convert.ToInt64(reader["author_id"]) : null
        };
    }
}