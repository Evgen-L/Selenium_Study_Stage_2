using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class SessionRepository : GenericDbRepository<Session>
{
    private const string InsertQuery = "INSERT INTO session (session_key, build_number) VALUES (@session_key, @build_number)";
    private const string UpdateQuery = "UPDATE session SET session_key=@session_key, build_number=@build_number WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM session WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM session WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM session";

    private const string ParamId = "@id";
    private const string ParamSessionKey = "@session_key";
    private const string ParamBuildNumber = "@build_number";

    private const string ColId = "id";
    private const string ColSessionKey = "session_key";
    private const string ColBuildNumber = "build_number";

    public override long Create(Session entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue(ParamSessionKey, entity.SessionKey);
        cmd.Parameters.AddWithValue(ParamBuildNumber, entity.BuildNumber);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Session? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Session> GetAll()
    {
        var list = new List<Session>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public override void Update(Session entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, entity.Id);
        cmd.Parameters.AddWithValue(ParamSessionKey, entity.SessionKey);
        cmd.Parameters.AddWithValue(ParamBuildNumber, entity.BuildNumber);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        cmd.ExecuteNonQuery();
    }

    protected override Session Map(IDataReader reader)
    {
        return new Session
        {
            Id = Convert.ToInt64(reader[ColId]),
            SessionKey = reader[ColSessionKey].ToString() ?? string.Empty,
            BuildNumber = Convert.ToInt64(reader[ColBuildNumber])
        };
    }
}