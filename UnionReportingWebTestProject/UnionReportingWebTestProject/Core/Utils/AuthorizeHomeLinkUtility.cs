namespace UnionReportingWebTestProject.Core.Utils;

public static class AuthorizeHomeLinkUtility
{
    public static string ConstructLink()
    {
        var accessData = ConfigManager.Instance.GetConfig().SessionSettings.AccessData;
        return string.Format(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl, accessData.Login, accessData.Password);
    }
}