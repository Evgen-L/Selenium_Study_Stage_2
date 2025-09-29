using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class StatusRepository : GenericDbRepository<Status>
{
    private const string InsertQuery = "INSERT INTO status (name) VALUES (@name)";
    private const string UpdateQuery = "UPDATE status SET name=@name WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM status WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM status WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM status";

    public override long Create(Status entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Status? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Status> GetAll()
    {
        var list = new List<Status>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(Status entity)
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

    protected override Status Map(IDataReader reader)
    {
        return new Status
        {
            Id = Convert.ToInt32(reader["id"]),
            Name = reader["name"].ToString() ?? string.Empty
        };
    }
}