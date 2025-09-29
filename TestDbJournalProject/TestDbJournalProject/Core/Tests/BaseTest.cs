using Aquality.Selenium.Core.Logging;
using TestDbJournalProject.Core.Utils;
using TestDbJournalProject.ProjectUnionReporting;
using TestDbJournalProject.ProjectUnionReporting.Models.TestData;
using TestDbJournalProject.ProjectUnionReporting.Repositories;

namespace TestDbJournalProject.Core.Tests;

public class BaseTest
{
    private DateTime startTime;
    
    [SetUp]
    public void SetUp()
    {
        startTime = DateTime.UtcNow;
        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
    }

    [TearDown]
    public void TearDown()
    {
        Logger.Instance.Info($"[END TEST] {TestContext.CurrentContext.Test.Name}");
        
        Logger.Instance.Info("[LOG] Test record in DB");
        var testRepo = new TestRepository();
        var dbTestData = TestDataManager<DbTestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.DbFileName);
        var endTime = DateTime.UtcNow;
        var recordedTest = testRepo.GetById(TestRecorder.RecordTestFromContext(TestContext.CurrentContext, startTime, endTime, dbTestData.StatusIds).Id);
        
        Assert.That(recordedTest, Is.Not.Null, "Test Recorder was not recorded.");

        Logger.Instance.Info($"Test recorded in DB with Id: {recordedTest.Id}{Environment.NewLine}");
    }
}