using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class TestRepository : GenericDbRepository<Test>
{
    protected override string TableName => "test";

    public long Create(Test entity)
    {
        var template = LoadSqlTemplate(InsertTemplate);
            
        var columns = GetColumnNamesForInsert();
        var parameters = columns.Select(col => $"@{col}").ToList();
            
        var query = template
            .Replace(TableNamePlaceholder, TableName)
            .Replace(ColumnsPlaceholder, string.Join(", ", columns))
            .Replace(ParamsPlaceholder, string.Join(", ", parameters));
            
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand($"{query}; {LastInsertIdQuery}", conn);
            
        foreach (var column in columns)
        {
            var value = GetPropertyValueByColumnName(entity, column);
            cmd.Parameters.AddWithValue($"@{column}", value ?? DBNull.Value);
        }

        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public Test? GetById(long id)
    {
        var template = LoadSqlTemplate(SelectByIdTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
            
        cmd.Parameters.AddWithValue(IdParameter, id);
            
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapEntity(reader) : null;
    }

    public IEnumerable<Test> GetAll()
    {
        var template = LoadSqlTemplate(SelectAllTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        var list = new List<Test>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();
            
        while (reader.Read())
        {
            list.Add(MapEntity(reader));
        }

        return list;
    }

    public void Update(Test entity)
    {
        var template = LoadSqlTemplate(UpdateTemplate);
            
        var updateColumns = GetColumnNamesForUpdate();
        var assignments = string.Join(", ", updateColumns.Select(col => $"{col} = @{col}"));
            
        var query = template
            .Replace(TableNamePlaceholder, TableName)
            .Replace(AssignmentsPlaceholder, assignments);
            
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
            
        foreach (var column in updateColumns)
        {
            var value = GetPropertyValueByColumnName(entity, column);
            cmd.Parameters.AddWithValue($"@{column}", value ?? DBNull.Value);
        }
            
        cmd.Parameters.AddWithValue(IdParameter, entity.Id);
            
        cmd.ExecuteNonQuery();
    }

    public void Delete(long id)
    {
        var template = LoadSqlTemplate(DeleteTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
            
        cmd.Parameters.AddWithValue(IdParameter, id);
        cmd.ExecuteNonQuery();
    }
    
    protected override Test MapEntity(IDataReader reader)
    {
        return new Test
        {
            Id = Convert.ToInt64(reader[GetColumnName("Id")]),
            Name = reader[GetColumnName("Name")].ToString() ?? string.Empty,
            StatusId = reader[GetColumnName("StatusId")] as int?,
            MethodName = reader[GetColumnName("MethodName")].ToString() ?? string.Empty,
            ProjectId = Convert.ToInt64(reader[GetColumnName("ProjectId")]),
            SessionId = Convert.ToInt64(reader[GetColumnName("SessionId")]),
            StartTime = reader[GetColumnName("StartTime")] as DateTime?,
            EndTime = reader[GetColumnName("EndTime")] as DateTime?,
            Env = reader[GetColumnName("Env")].ToString() ?? string.Empty,
            Browser = reader[GetColumnName("Browser")].ToString(),
            AuthorId = reader[GetColumnName("AuthorId")] != DBNull.Value 
                ? Convert.ToInt64(reader[GetColumnName("AuthorId")]) 
                : null
        };
    }
}