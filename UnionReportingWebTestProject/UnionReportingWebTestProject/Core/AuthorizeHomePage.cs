using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

namespace UnionReportingWebTestProject.Core;

public static class AuthorizeHomePage
{
    public static string ConstructLink()
    {
        var accessData = ConfigManager.Instance.GetConfig().SessionSettings.AccessData;
        return string.Format(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl, accessData.Login, accessData.Password);
    }
}