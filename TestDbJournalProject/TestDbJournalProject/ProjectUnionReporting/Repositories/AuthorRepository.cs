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
    
    private const string ParamId = "@id";
    private const string ParamName = "@name";
    private const string ParamLogin = "@login";
    private const string ParamEmail = "@email";
    
    private const string ColId = "id";
    private const string ColName = "name";
    private const string ColLogin = "login";
    private const string ColEmail = "email";

    public override long Create(Author entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{InsertQuery}; {LastIdQuery}", conn);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        cmd.Parameters.AddWithValue(ParamLogin, entity.Login);
        cmd.Parameters.AddWithValue(ParamEmail, entity.Email);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public override Author? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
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
        {
            list.Add(Map(reader));
        }
        
        return list;
    }

    public override void Update(Author entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, entity.Id);
        cmd.Parameters.AddWithValue(ParamName, entity.Name);
        cmd.Parameters.AddWithValue(ParamLogin, entity.Login);
        cmd.Parameters.AddWithValue(ParamEmail, entity.Email);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue(ParamId, id);
        cmd.ExecuteNonQuery();
    }

    protected override Author Map(IDataReader reader)
    {
        return new Author
        {
            Id = Convert.ToInt64(reader[ColId]),
            Name = reader[ColName].ToString() ?? string.Empty,
            Login = reader[ColLogin].ToString() ?? string.Empty,
            Email = reader[ColEmail].ToString() ?? string.Empty
        };
    }
}