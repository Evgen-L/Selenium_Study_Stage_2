using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class ProjectRepository : GenericDbRepository<Project>
{
    private const string InsertQuery = "INSERT INTO project (name) VALUES (@name)";
    private const string UpdateQuery = "UPDATE project SET name=@name WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM project WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM project WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM project";

    private const string ParamId = "@id";
    private const string ParamName = "@name";

    private const string ColId = "id";
    private const string ColName = "name";

    public override long Create(Project entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Project? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Project> GetAll()
    {
        var list = new List<Project>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            list.Add(Map(reader));
        }
        
        return list;
    }

    public override void Update(Project entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, entity.Id);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        cmd.ExecuteNonQuery();
    }

    protected override Project Map(IDataReader reader)
    {
        return new Project
        {
            Id = Convert.ToInt64(reader[ColId]),
            Name = reader[ColName].ToString() ?? string.Empty
        };
    }
}