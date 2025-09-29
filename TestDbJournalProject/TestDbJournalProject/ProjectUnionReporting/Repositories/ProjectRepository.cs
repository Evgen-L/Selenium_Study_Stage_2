using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class ProjectRepository : GenericDbRepository<Project>
{
    private const string InsertQuery = "INSERT INTO project (name) VALUES (@name)";
    private const string UpdateQuery = "UPDATE project SET name = @name WHERE id = @id";
    private const string DeleteQuery = "DELETE FROM project WHERE id = @id";
    private const string GetByIdQuery = "SELECT * FROM project WHERE id = @id";
    private const string GetAllQuery = "SELECT * FROM project";

    public override long Create(Project entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Project? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);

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
            list.Add(Map(reader));

        return list;
    }

    public override void Update(Project entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override Project Map(IDataReader reader)
    {
        return new Project
        {
            Id = Convert.ToInt64(reader["id"]),
            Name = reader["name"].ToString()
        };
    }
}