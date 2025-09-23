namespace TestJsonPlaceholderApiProject.Core.Utils;

public static class ProjectPathsUtility
{
    private const string Resources = "Resources";
    private const string ParentDirectorySymbol = "..";
    
    public static string Root => Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ParentDirectorySymbol, ParentDirectorySymbol, ParentDirectorySymbol));
    public static string GetDataFilePath(string relativeFileName) => Path.Combine(Root, Resources, relativeFileName);
}