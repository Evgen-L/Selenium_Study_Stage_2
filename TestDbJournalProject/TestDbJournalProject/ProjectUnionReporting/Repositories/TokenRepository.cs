using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class TokenRepository : GenericDbRepository<Token>
{
    private const string InsertQuery = "INSERT INTO token (value, variant_id) VALUES (@value, @variant_id)";
    private const string UpdateQuery = "UPDATE token SET value = @value, variant_id = @variant_id WHERE id = @id";
    private const string DeleteQuery = "DELETE FROM token WHERE id = @id";
    private const string GetByIdQuery = "SELECT * FROM token WHERE id = @id";
    private const string GetAllQuery = "SELECT * FROM token";

    public override void Create(Token entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@value", entity.Value);
        cmd.Parameters.AddWithValue("@variant_id", entity.VariantId);
        cmd.ExecuteNonQuery();
    }

    public override Token? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Token> GetAll()
    {
        var list = new List<Token>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(Map(reader));
        return list;
    }

    public override void Update(Token entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@value", entity.Value);
        cmd.Parameters.AddWithValue("@variant_id", entity.VariantId);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override Token Map(IDataReader reader)
    {
        return new Token
        {
            Id = Convert.ToInt32(reader["id"]),
            Value = reader["value"].ToString() ?? string.Empty,
            VariantId = Convert.ToInt32(reader["variant_id"])
        };
    }
}