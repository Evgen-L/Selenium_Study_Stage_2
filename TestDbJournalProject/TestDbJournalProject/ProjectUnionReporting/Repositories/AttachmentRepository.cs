using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class AttachmentRepository : GenericDbRepository<Attachment>
{
    private const string InsertQuery = "INSERT INTO attachment (content, content_type, test_id) VALUES (@content, @content_type, @test_id)";
    private const string UpdateQuery = "UPDATE attachment SET content=@content, content_type=@content_type, test_id=@test_id WHERE id=@id";
    private const string DeleteQuery = "DELETE FROM attachment WHERE id=@id";
    private const string GetByIdQuery = "SELECT * FROM attachment WHERE id=@id";
    private const string GetAllQuery = "SELECT * FROM attachment";

    public override void Create(Attachment entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(InsertQuery, conn);
        cmd.Parameters.AddWithValue("@content", entity.Content);
        cmd.Parameters.AddWithValue("@content_type", entity.ContentType);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.ExecuteNonQuery();
    }

    public override Attachment? GetById(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetByIdQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public override IEnumerable<Attachment> GetAll()
    {
        var list = new List<Attachment>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(GetAllQuery, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public override void Update(Attachment entity)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(UpdateQuery, conn);
        cmd.Parameters.AddWithValue("@id", entity.Id);
        cmd.Parameters.AddWithValue("@content", entity.Content);
        cmd.Parameters.AddWithValue("@content_type", entity.ContentType);
        cmd.Parameters.AddWithValue("@test_id", entity.TestId);
        cmd.ExecuteNonQuery();
    }

    public override void Delete(long id)
    {
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(DeleteQuery, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    protected override Attachment Map(IDataReader reader)
    {
        return new Attachment
        {
            Id = Convert.ToInt64(reader["id"]),
            Content = (byte[])reader["content"],
            ContentType = reader["content_type"].ToString() ?? string.Empty,
            TestId = Convert.ToInt64(reader["test_id"])
        };
    }
}