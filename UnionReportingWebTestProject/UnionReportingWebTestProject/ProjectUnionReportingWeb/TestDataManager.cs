using Aquality.Selenium.Core.Logging;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb;

public class TestDataManager
{
    private const string TestDataFileName = "testdata.json";
    
    public static ProjectData ProjectData => GetTestData<ProjectData>(nameof(ProjectData)); 
    public static string ImageContentType => GetTestData<string>(nameof(ImageContentType));
    public static int VariantNumber => GetTestData<int>(nameof(VariantNumber));
    
    private static TSection GetTestData<TSection>(string section)
    {
        Logger.Instance.Debug($"[TEST DATA] Loading test data from file {TestDataFileName}");
        var path = ProjectPathsUtility.GetDataFilePath(TestDataFileName);
        var data = JsonHelper.LoadFromFile<TSection>(path, section);
        Logger.Instance.Debug("[TEST DATA] Test data loaded successfully");
        
        return data;
    }
}