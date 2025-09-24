namespace TestJsonPlaceholderApiProject.Core.Utils;

public static class EndPointsUtility
{
    private const string Separator = "/";

    public static string ConstructEndpoint(params object[] points)
    {
        return string.Join(Separator, points.Select(point => point.ToString()));
    }
}