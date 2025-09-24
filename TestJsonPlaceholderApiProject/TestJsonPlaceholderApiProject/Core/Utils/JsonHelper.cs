using System.Text.Json;
using System.Text.Json.Serialization;

namespace TestJsonPlaceholderApiProject.Core.Utils;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    
    public static T LoadFromFile<T>(string path)
    {
        var json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<T>(json, options) 
               ?? throw new InvalidOperationException($"Failed to deserialize JSON file: {path}");
    }
}