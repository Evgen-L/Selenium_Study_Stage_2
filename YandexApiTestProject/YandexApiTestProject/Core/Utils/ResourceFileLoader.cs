namespace YandexApiTestProject.Core.Utils;

public static class ResourceFileLoader
{
    private const string Resources = "Resources";

    public static byte[] LoadFile(params string[] relativeParts)
    {
        var path = Path.Combine(ProjectPathsUtility.GetRoot(), Resources, Path.Combine(relativeParts));
        return File.ReadAllBytes(path);
    }
}