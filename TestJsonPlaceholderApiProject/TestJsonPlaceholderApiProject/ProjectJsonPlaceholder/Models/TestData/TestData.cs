namespace TestJsonPlaceholderApiProject.ProjectJsonPlaceholder.Models.TestData;

public class TestData
{
    public PostData PostData { get; set; } = new();
    public UserData UserData { get; set; } = new();
    public JsonResponseDefaults JsonResponseDefaults { get; set; }
}

public class JsonResponseDefaults
{
    public required string EmptyBodySymbol { get; set; } 
    public required string ContentJsonType { get; set; }
}