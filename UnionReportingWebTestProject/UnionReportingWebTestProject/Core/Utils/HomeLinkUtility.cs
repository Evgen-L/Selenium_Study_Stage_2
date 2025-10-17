using UnionReportingWebTestProject.ProjectUnionReportingWeb;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;

namespace UnionReportingWebTestProject.Core.Utils;

public static class HomeLinkUtility
{
    public static string GetHomeLink()
    {
        var credentionalsData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName).CredentionalsData;
        return string.Format(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl, credentionalsData.Login, credentionalsData.Password);
    }
}