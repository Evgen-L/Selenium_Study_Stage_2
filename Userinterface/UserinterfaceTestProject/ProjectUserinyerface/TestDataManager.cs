using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Utils;
using Userinterface.ProjectUserinyerface.Models.TestData;

namespace Userinterface.ProjectUserinyerface;

public static class TestDataManager
{
    private static TestData _data;

    public static TestData GetTestData()
    {
        if (_data == null)
        {
            Logger.Instance.Debug("[TEST DATA] Loading test data from file");
            var path = ProjectPathsUtility.GetDataFilePath("testdata.json");
            _data = JsonHelper.LoadFromFile<TestData>(path);
            Logger.Instance.Debug("[TEST DATA] Test data loaded successfully");
        }
        return _data;
    }
}