using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace UnionReportingWebTestProject.Core.Utils;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    
    public static T LoadFromFile<T>(string path, string? section = null)
    {
        var json = File.ReadAllText(path);
        
        if (!string.IsNullOrEmpty(section))
        {
            var jsonNode = JsonNode.Parse(json);
            var sectionNode = jsonNode[section] ?? throw new KeyNotFoundException($"Section '{section}' not found in JSON file: {path}");
            return sectionNode.Deserialize<T>(options) ?? throw new InvalidOperationException($"Failed to deserialize section: {section} in JSON file: {path}");
        }

        return JsonSerializer.Deserialize<T>(json, options) ?? throw new InvalidOperationException($"Failed to deserialize JSON file: {path}");
    }
}