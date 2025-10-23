using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

namespace UnionReportingWebTestProject.Core;

public static class AuthorizeHomePage
{
    public static string ConstructLink()
    {
        var accessData = ConfigManager.Config.SessionSettings.AccessData;
        return string.Format(ConfigManager.Config.SessionSettings.HomeUrl, accessData.Login, accessData.Password);
    }
}