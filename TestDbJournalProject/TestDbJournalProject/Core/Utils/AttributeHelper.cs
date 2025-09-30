using System.Reflection;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestDbJournalProject.Core.Utils;

public static class AttributeHelper
{
    private const string IdColumnName = "id";

    public static string GetDescription<T>(string propertyName)
    {
        var property = typeof(T).GetProperty(propertyName);
        if (property == null)
            throw new ArgumentException($"Property {propertyName} not found in type {typeof(T).Name}");

        var attribute = property.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? propertyName.ToLower();
    }

    public static Dictionary<string, string> GetPropertyDescriptions<T>()
    {
        return typeof(T).GetProperties()
            .Where(property => property.GetCustomAttribute<DescriptionAttribute>() != null)
            .ToDictionary(
                property => property.Name,
                property => property.GetCustomAttribute<DescriptionAttribute>()!.Description
            );
    }

    public static List<string> GetColumnNamesForInsert<T>()
    {
        return typeof(T).GetProperties()
            .Where(property =>
            {
                var attribute = property.GetCustomAttribute<DescriptionAttribute>();
                return attribute != null && attribute.Description != IdColumnName;
            })
            .Select(property => property.GetCustomAttribute<DescriptionAttribute>()!.Description)
            .ToList();
    }

    public static List<string> GetColumnNamesForUpdate<T>()
    {
        return typeof(T).GetProperties()
            .Where(property =>
            {
                var attribute = property.GetCustomAttribute<DescriptionAttribute>();
                return attribute != null && attribute.Description != IdColumnName;
            })
            .Select(property => property.GetCustomAttribute<DescriptionAttribute>()!.Description)
            .ToList();
    }
}