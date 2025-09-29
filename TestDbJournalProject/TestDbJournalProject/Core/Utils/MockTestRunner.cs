using Aquality.Selenium.Core.Logging;
using TestDbJournalProject.ProjectUnionReporting.Models;
using TestJsonPlaceholderApiProject.Core.Utils;

namespace TestDbJournalProject.Core.Utils;

public static class MockTestRunner
{
    public static void RunTests(List<Test> tests, int mockTestSecondsRunTime, List<int> mockTestStatusIds)
    {
        foreach (var test in tests)
        {
            Logger.Instance.Info($"[MOCK RUNNER] Starting test {test.Name} with Id: {test.Id}");

            test.StartTime = DateTime.UtcNow;
            test.EndTime = DateTime.UtcNow.AddSeconds(mockTestSecondsRunTime);

            test.StatusId = GetRandomResultStatus(mockTestStatusIds);

            Logger.Instance.Info($"[MOCK RUNNER] Finished test {test.Name} with StatusId: {test.StatusId}");
        }
    }

    private static int GetRandomResultStatus(List<int> mockTestStatusIds)
    {
        if (mockTestStatusIds.Count == 0)
        {
            Logger.Instance.Error("[MOCK RUNNER] No status found. Must be empty list in db-testdata.json");
            throw new InvalidOperationException();
        }

        var index = RandomUtility.Next(mockTestStatusIds.Count);
        return mockTestStatusIds[index];
    }
}