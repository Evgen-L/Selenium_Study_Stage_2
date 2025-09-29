using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class AuthorRepository : GenericDbRepository<Author>
{
    private const string InsertQuery = "INSERT INTO author (name, login, email) VALUES (@name, @login, @email)";
    private const string UpdateQuery = "UPDATE author SET name=@name, login=@login, email=@email WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM author WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM author WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM author";

    public override long Create(Author entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@login", entity.Login);
        cmd.Parameters.AddWithValue("@email", entity.Email);
        
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Author? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Author> GetAll()
    {
        var list = new List<Author>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public override void Update(Author entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@name", entity.Name);
        cmd.Parameters.AddWithValue("@login", entity.Login);
        cmd.Parameters.AddWithValue("@email", entity.Email);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override Author Map(IDataReader reader)
    {
        return new Author
        {
            Id = Convert.ToInt64(reader["id"]),
            Name = reader["name"].ToString() ?? string.Empty,
            Login = reader["login"].ToString() ?? string.Empty,
            Email = reader["email"].ToString() ?? string.Empty
        };
    }
}