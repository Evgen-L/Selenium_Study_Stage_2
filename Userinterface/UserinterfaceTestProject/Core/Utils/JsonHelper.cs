using System.Text.Json;
using System.Text.Json.Serialization;

namespace Userinterface.Core.Utils;

public static class JsonHelper
{
    private static JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    
    public static T LoadFromFile<T>(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"JSON file not found: {path}");
        }

        var json = File.ReadAllText(path);

        var result = JsonSerializer.Deserialize<T>(json, _options);

        if (result == null)
        {
            throw new InvalidOperationException($"Failed to deserialize JSON file: {path}");
        }
        
        return result;
    }
}