using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using NLog.Targets;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Utils;

namespace UnionReportingWebTestProject.Core.Tests;

public class BaseTest
{
    private string startTime;
    
    [SetUp]
    public void SetUp()
    {
        if (TestSessionContext.Target is null)
        {
            TestSessionContext.Target = new MemoryTarget();
            Logger.Instance.AddTarget(TestSessionContext.Target);
        }
        else
        {
            TestSessionContext.Target.Logs.Clear();
        }

        startTime = GetCurrentTime();
        
        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(HomeLinkUtility.GetHomeLink());
    }

    [TearDown]
    public void TearDown()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var result = TestContext.CurrentContext.Result.Outcome.Status.ToString();
        var endTime = GetCurrentTime();
        
        Logger.Instance.Info($"[END TEST] {testName} with result: {result}{Environment.NewLine}");
        
        TestSessionContext.TestData = new TestCreationData
        {
            TestName = TestContext.CurrentContext.Test.Name,
            MethodName = TestContext.CurrentContext.Test.MethodName,
            Status = result,
            Environment = Environment.UserName,
            StartTime = startTime,
            EndTime = endTime,
            LogContent = string.Join(Environment.NewLine, TestSessionContext.Target.Logs)
        };

        AqualityServices.Browser.Quit();
    }

    private string GetCurrentTime()
    {
        return DateTime.UtcNow.ToString(TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName).TestRecordData.TimeRecordFormat);
    }
}