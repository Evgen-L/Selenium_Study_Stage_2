using TestDbJournalProject.Core;
using TestDbJournalProject.Core.Utils;
using TestDbJournalProject.ProjectUnionReporting.Models;
using TestDbJournalProject.ProjectUnionReporting.Models.TestData;
using TestDbJournalProject.ProjectUnionReporting.Repositories;

namespace TestDbJournalProject.ProjectUnionReporting.Tests;

public class MockRunnerTest
{
    private List<Test> createdTests;
    
    [Test]
    public void RepeatedDigitsIdTestsRunUpdateCorrectly()
    {
        var sessionSettings = ConfigManager.Instance.GetConfig().SessionSettings;
        var dbTestData = TestDataManager<DbTestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.DbFileName);
        var testRepo = new TestRepository();

        var selectedTests = testRepo.GetAll()
            .Where(test => test.Id.ToString()
                .GroupBy(digit => digit)
                .Any(digitGroup => digitGroup.Count() >= dbTestData.RepeatingDigitsNum))
            .Take(dbTestData.MaxRepeatingDigitsIdTestsNum)
            .ToList();

        createdTests = [];

        foreach (var original in selectedTests)
        {
            var copyTest = new Test
            {
                Name = original.Name,
                MethodName = original.MethodName,
                ProjectId = TestRecorder.GetOrCreateProject(sessionSettings.ProjectInfo).Id,
                SessionId = TestRecorder.GetOrCreateSession(
                    $"{DateTime.UtcNow:yyyyMMddHHmmss}",
                    sessionSettings.ProjectInfo.BuildNumber).Id,
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddSeconds(dbTestData.MockTestSecondsRunTime),
                Env = Environment.UserName,
                Browser = sessionSettings.Browser,
                AuthorId = TestRecorder.GetOrCreateAuthor(sessionSettings.AuthorInfo).Id
            };

            copyTest.Id = testRepo.Create(copyTest);
            createdTests.Add(copyTest);
        }

        MockTestRunner.RunTests(createdTests, dbTestData.MockTestSecondsRunTime, dbTestData.MockTestStatusIds);

        Assert.Multiple(() =>
        {
            foreach (var test in createdTests)
            {
                var updated = testRepo.GetById(test.Id);
                Assert.That(updated, Is.Not.Null, $"Test with Id: {test.Id} was not created in DB.");
            }
        });

        foreach (var test in createdTests)
        {
            testRepo.Delete(test.Id);
        }
    }
    
    [TearDown]
    public void Cleanup()
    {
        var testRepo = new TestRepository();
        
        foreach (var test in createdTests)
        {
            testRepo.Delete(test.Id);
        }
        createdTests.Clear();
    }
}