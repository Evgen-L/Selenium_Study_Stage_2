using Aquality.Selenium.Core.Logging;
using TestJsonPlaceholderApiProject.Core.Utils;

namespace TestDbJournalProject.ProjectUnionReporting;

public class TestDataManager<T>
{
    private static T? data;

    public static T GetTestData(string testDataFileName)
    {
        if (data == null)
        {
            Logger.Instance.Debug($"[TEST DATA] Loading test data from file {testDataFileName}");
            var path = ProjectPathsUtility.GetDataFilePath(testDataFileName);
            data = JsonHelper.LoadFromFile<T>(path);
            Logger.Instance.Debug("[TEST DATA] Test data loaded successfully");
        }
        return data;
    }
}