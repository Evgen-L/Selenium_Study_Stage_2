using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

namespace UnionReportingWebTestProject.Core;

public static class AuthorizeHomePage
{
    public static string ConstructLink(string login, string password)
    {
        return string.Format(ConfigManager.Config.SessionSettings.HomeUrl, login, password);
    }
}