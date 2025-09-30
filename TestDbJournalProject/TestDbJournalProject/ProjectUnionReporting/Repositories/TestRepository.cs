using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class TestRepository : GenericDbRepository<Test>
{
    private const string InsertQuery = @"
        INSERT INTO test (name, status_id, method_name, project_id, session_id, start_time, end_time, env, browser, author_id)
        VALUES (@name, @status_id, @method_name, @project_id, @session_id, @start_time, @end_time, @env, @browser, @author_id)";

    private const string UpdateQuery = @"
        UPDATE test
        SET name=@name, status_id=@status_id, method_name=@method_name, project_id=@project_id, session_id=@session_id,
            start_time=@start_time, end_time=@end_time, env=@env, browser=@browser, author_id=@author_id
        WHERE id=@id";

    private const string DeleteQuery = "DELETE FROM test WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM test WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM test";
    
    private const string ParamId = "@id";
    private const string ParamName = "@name";
    private const string ParamStatusId = "@status_id";
    private const string ParamMethodName = "@method_name";
    private const string ParamProjectId = "@project_id";
    private const string ParamSessionId = "@session_id";
    private const string ParamStartTime = "@start_time";
    private const string ParamEndTime = "@end_time";
    private const string ParamEnv = "@env";
    private const string ParamBrowser = "@browser";
    private const string ParamAuthorId = "@author_id";
    
    private const string ColId = "id";
    private const string ColName = "name";
    private const string ColStatusId = "status_id";
    private const string ColMethodName = "method_name";
    private const string ColProjectId = "project_id";
    private const string ColSessionId = "session_id";
    private const string ColStartTime = "start_time";
    private const string ColEndTime = "end_time";
    private const string ColEnv = "env";
    private const string ColBrowser = "browser";
    private const string ColAuthorId = "author_id";

    public override long Create(Test entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        cmd.Parameters.AddWithValue(ParamStatusId, entity.StatusId);
        cmd.Parameters.AddWithValue(ParamMethodName, entity.MethodName);
        cmd.Parameters.AddWithValue(ParamProjectId, entity.ProjectId);
        cmd.Parameters.AddWithValue(ParamSessionId, entity.SessionId);
        cmd.Parameters.AddWithValue(ParamStartTime, entity.StartTime);
        cmd.Parameters.AddWithValue(ParamEndTime, entity.EndTime);
        cmd.Parameters.AddWithValue(ParamEnv, entity.Env);
        cmd.Parameters.AddWithValue(ParamBrowser, entity.Browser ?? string.Empty);
        cmd.Parameters.AddWithValue(ParamAuthorId, entity.AuthorId);

        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Test? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Test> GetAll()
    {
        var list = new List<Test>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public override void Update(Test entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, entity.Id);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        cmd.Parameters.AddWithValue(ParamStatusId, entity.StatusId);
        cmd.Parameters.AddWithValue(ParamMethodName, entity.MethodName);
        cmd.Parameters.AddWithValue(ParamProjectId, entity.ProjectId);
        cmd.Parameters.AddWithValue(ParamSessionId, entity.SessionId);
        cmd.Parameters.AddWithValue(ParamStartTime, entity.StartTime);
        cmd.Parameters.AddWithValue(ParamEndTime, entity.EndTime);
        cmd.Parameters.AddWithValue(ParamEnv, entity.Env);
        cmd.Parameters.AddWithValue(ParamBrowser, entity.Browser ?? string.Empty);
        cmd.Parameters.AddWithValue(ParamAuthorId, entity.AuthorId);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        cmd.ExecuteNonQuery();
    }

    protected override Test Map(IDataReader reader)
    {
        return new Test
        {
            Id = Convert.ToInt64(reader[ColId]),
            Name = reader[ColName].ToString() ?? string.Empty,
            StatusId = reader[ColStatusId] as int?,
            MethodName = reader[ColMethodName].ToString() ?? string.Empty,
            ProjectId = Convert.ToInt64(reader[ColProjectId]),
            SessionId = Convert.ToInt64(reader[ColSessionId]),
            StartTime = reader[ColStartTime] as DateTime?,
            EndTime = reader[ColEndTime] as DateTime?,
            Env = reader[ColEnv].ToString() ?? string.Empty,
            Browser = reader[ColBrowser].ToString(),
            AuthorId = reader[ColAuthorId] != DBNull.Value ? Convert.ToInt64(reader[ColAuthorId]) : null
        };
    }
}