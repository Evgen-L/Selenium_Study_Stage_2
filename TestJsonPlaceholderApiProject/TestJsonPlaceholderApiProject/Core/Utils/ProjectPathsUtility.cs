namespace TestJsonPlaceholderApiProject.Core.Utils;

public static class ProjectPathsUtility
{
    private const string Resources = "Resources";
    private const string ParentDirectorySymbol = "..";

    public static string GetRoot()
    {
        return Path.GetFullPath(
            Path.Combine(Enumerable.Repeat(ParentDirectorySymbol, 3)
                .Prepend(AppDomain.CurrentDomain.BaseDirectory).ToArray())
        );
    }

    public static string GetDataFilePath(string relativeFileName) => Path.Combine(GetRoot(), Resources, relativeFileName);
}