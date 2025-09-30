using System.Data;
using System.Reflection;
using MySql.Data.MySqlClient;
using TestDbJournalProject.Core.Utils;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.Core;

public abstract class GenericDbRepository<T> where T : class
{
    protected abstract string TableName { get; }
        
    protected const string InsertTemplate = "insert";
    protected const string UpdateTemplate = "update";
    protected const string DeleteTemplate = "delete";
    protected const string SelectByIdTemplate = "selectById";
    protected const string SelectAllTemplate = "selectAll";
        
    protected const string TableNamePlaceholder = "{TableName}";
    protected const string ColumnsPlaceholder = "{Columns}";
    protected const string ParamsPlaceholder = "{Params}";
    protected const string AssignmentsPlaceholder = "{Assignments}";
        
    protected const string LastInsertIdQuery = "SELECT LAST_INSERT_ID();";
    protected const string IdParameter = $"@{IdAttribute}";
    
    private const string IdAttribute = "id";
    private const string SqlFolder = "Sql";
    private const string SqlExtension = ".sql";
    private const string ParameterPrefix = "@";
    private const string ParamsSeparator = ", ";

    protected string LoadSqlTemplate(string templateName)
    {
        return ResourceFileLoader.LoadTextFrom(SqlFolder, $"{templateName}{SqlExtension}");
    }

    protected string GetColumnName(string propertyName)
    {
        return AttributeHelper.GetDescription<T>(propertyName);
    }

    protected List<string> GetColumnNamesForInsert()
    {
        return AttributeHelper.GetColumnNamesForInsert<T>();
    }

    protected List<string> GetColumnNamesForUpdate()
    {
        return AttributeHelper.GetColumnNamesForUpdate<T>();
    }

    protected object? GetPropertyValueByColumnName(T entity, string columnName)
    {
        var properties = typeof(T).GetProperties();
        var property = properties.FirstOrDefault(currentProperty => 
        {
            var attribute = currentProperty.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description == columnName;
        });

        return property?.GetValue(entity);
    }

    protected abstract T MapEntity(IDataReader reader);
    
    public virtual long Create(T entity)
    {
        var template = LoadSqlTemplate(InsertTemplate);
            
        var columns = GetColumnNamesForInsert();
        var parameters = columns.Select(column => $"{ParameterPrefix}{column}").ToList();
            
        var query = template
            .Replace(TableNamePlaceholder, TableName)
            .Replace(ColumnsPlaceholder, string.Join(ParamsSeparator, columns))
            .Replace(ParamsPlaceholder, string.Join(ParamsSeparator, parameters));
            
        using var connection = DatabaseProvider.CreateConnection();
        using var command = new MySqlCommand($"{query}; {LastInsertIdQuery}", connection);
            
        foreach (var column in columns)
        {
            var value = GetPropertyValueByColumnName(entity, column);
            command.Parameters.AddWithValue($"{ParameterPrefix}{column}", value ?? DBNull.Value);
        }

        return Convert.ToInt64(command.ExecuteScalar());
    }

    public virtual T? GetById(long id)
    {
        var template = LoadSqlTemplate(SelectByIdTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        using var connection = DatabaseProvider.CreateConnection();
        using var command = new MySqlCommand(query, connection);
            
        command.Parameters.AddWithValue(IdParameter, id);
            
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapEntity(reader) : null;
    }

    public virtual IEnumerable<T> GetAll()
    {
        var template = LoadSqlTemplate(SelectAllTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        var list = new List<T>();
        using var connection = DatabaseProvider.CreateConnection();
        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();
            
        while (reader.Read())
        {
            list.Add(MapEntity(reader));
        }

        return list;
    }

    public virtual void Update(T entity)
    {
        var template = LoadSqlTemplate(UpdateTemplate);
            
        var updateColumns = GetColumnNamesForUpdate();
        var assignments = string.Join(", ", updateColumns.Select(column => $"{column} = {ParameterPrefix}{column}"));
            
        var query = template
            .Replace(TableNamePlaceholder, TableName)
            .Replace(AssignmentsPlaceholder, assignments);
            
        using var connection = DatabaseProvider.CreateConnection();
        using var command = new MySqlCommand(query, connection);
            
        foreach (var column in updateColumns)
        {
            var value = GetPropertyValueByColumnName(entity, column);
            command.Parameters.AddWithValue($"{ParameterPrefix}{column}", value ?? DBNull.Value);
        }
            
        var idProperty = typeof(T).GetProperties().FirstOrDefault(property => 
            property.GetCustomAttribute<DescriptionAttribute>()?.Description == IdAttribute);
        var idValue = idProperty?.GetValue(entity);
        command.Parameters.AddWithValue(IdParameter, idValue);
            
        command.ExecuteNonQuery();
    }

    public virtual void Delete(long id)
    {
        var template = LoadSqlTemplate(DeleteTemplate);
        var query = template.Replace(TableNamePlaceholder, TableName);
            
        using var connection = DatabaseProvider.CreateConnection();
        using var command = new MySqlCommand(query, connection);
            
        command.Parameters.AddWithValue(IdParameter, id);
        command.ExecuteNonQuery();
    }

    protected T MapEntityAuto(IDataReader reader)
    {
        var entity = Activator.CreateInstance<T>();
        var descriptions = AttributeHelper.GetPropertyDescriptions<T>();
        
        foreach (var (propertyName, columnName) in descriptions)
        {
            var property = typeof(T).GetProperty(propertyName);
            if (property == null) continue;
            
            var value = reader[columnName];
            if (value == DBNull.Value)
            {
                if (property.PropertyType.IsValueType && 
                    Nullable.GetUnderlyingType(property.PropertyType) == null)
                    continue;
                value = null;
            }
            
            try
            {
                if (value != null)
                {
                    var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    property.SetValue(entity, Convert.ChangeType(value, targetType));
                }
                else
                {
                    property.SetValue(entity, null);
                }
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    $"Error mapping column '{columnName}' to property '{property.Name}'. " +
                    $"Value: '{value}', Target type: {property.PropertyType}", exception);
            }
        }
        
        return entity;
    }
}