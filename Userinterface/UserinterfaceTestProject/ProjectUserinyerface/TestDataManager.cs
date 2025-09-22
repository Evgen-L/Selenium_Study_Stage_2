using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Utils;
using Userinterface.ProjectUserinyerface.Models.TestData;

namespace Userinterface.ProjectUserinyerface;

public static class TestDataManager
{
    private static TestData data;

    public static TestData GetTestData()
    {
        if (data == null)
        {
            Logger.Instance.Debug("[TEST DATA] Loading test data from file");
            var path = ProjectPathsUtility.GetDataFilePath("testdata.json");
            data = JsonHelper.LoadFromFile<TestData>(path);
            Logger.Instance.Debug("[TEST DATA] Test data loaded successfully");
        }
        return data;
    }
}