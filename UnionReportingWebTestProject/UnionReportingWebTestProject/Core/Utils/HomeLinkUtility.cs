namespace UnionReportingWebTestProject.Core.Utils;

public static class HomeLinkUtility
{
    public static string GetHomeLink()
    {
        var credentionalsData = ConfigManager.Instance.GetConfig().SessionSettings.AccessData;
        return string.Format(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl, credentionalsData.Login, credentionalsData.Password);
    }
}