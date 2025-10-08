using System.Text.Json.Serialization;

namespace YandexApiTestProject.ProjectYandexApi.Models;

public class FileItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("origin_path")]
    public string OriginPath { get; set; }
    
    [JsonPropertyName("path")]
    public string Path { get; set; }
}