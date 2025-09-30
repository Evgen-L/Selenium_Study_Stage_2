using System.Data;
using System.Reflection;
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
    protected const string IdParameter = "@id";
    
    private const string SqlFolder = "Sql";
    private const string SqlExtension = ".sql";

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
        var property = properties.FirstOrDefault(p => 
        {
            var attr = p.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description == columnName;
        });

        return property?.GetValue(entity);
    }

    protected abstract T MapEntity(IDataReader reader);
    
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
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error mapping column '{columnName}' to property '{property.Name}'. Value: '{value}', Target type: {property.PropertyType}", ex);
            }
        }
    
        return entity;
    }
}