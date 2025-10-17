namespace UnionReportingWebTestProject.Core.Utils;

public static class LogsUtility
{
    private const char SpaceChar = ' ';
    private const char TabChar = '\t';
    private const char CarriageReturnChar = '\r';
    private const char NewLineChar = '\n';

    public static string NormalizeLogs(string logs)
    {
        char[] separators = [SpaceChar, TabChar, CarriageReturnChar, NewLineChar];
        return string.Join(string.Empty, logs.Split(separators, StringSplitOptions.RemoveEmptyEntries));
    }
}