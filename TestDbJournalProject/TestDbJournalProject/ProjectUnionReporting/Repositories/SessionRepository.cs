using System.Data;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core;
using TestDbJournalProject.ProjectUnionReporting.Models;

namespace TestDbJournalProject.ProjectUnionReporting.Repositories;

public class SessionRepository : GenericDbRepository<Session>
{
    protected override string TableName => "session";

    public long Create(Session entity)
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

    public Session? GetById(long id)
    {
        var template = LoadSqlTemplate(SelectByIdTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
            
        cmd.Parameters.AddWithValue(IdParameter, id);
            
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapEntity(reader) : null;
    }

    public IEnumerable<Session> GetAll()
    {
        var template = LoadSqlTemplate(SelectAllTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        var list = new List<Session>();
        using var conn = DatabaseProvider.CreateConnection();
        using var cmd = new MySqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();
            
        while (reader.Read())
        {
            list.Add(MapEntity(reader));
        }

        return list;
    }

    public void Update(Session entity)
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
    
    protected override Session MapEntity(IDataReader reader)
    {
        return MapEntityAuto(reader);
    }
}