using TestJsonPlaceholderApiProject.Core.Utils;

namespace TestDbJournalProject.Core.Utils;

public static class ResourceFileLoader
{
    private const string Resources = "Resources";
    
    public static string LoadTextFrom(params string[] relativeParts)
    {
        var path = Path.Combine(ProjectPathsUtility.GetRoot(), Resources, Path.Combine(relativeParts));
        return File.ReadAllText(path);
    } 
}