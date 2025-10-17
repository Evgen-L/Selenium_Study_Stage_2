using System.Globalization;
using System.Net;
using System.Reflection;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using NLog.Targets;
using UnionReportingWebTestProject.Core;
using UnionReportingWebTestProject.Core.Tests;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Repositories;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Tests;

public class UnionReportingTest : BaseTest
{
    private MemoryTarget memoryTarget;
    private string createdProjectName;
    private string sid;

    private string previousTestName;
    private string previousTestMethodName;
    private string previousTestStatus;
    private string previousTestStartTime;
    private string previousTestEndTime;
    private string environment;
    private string previousTestLogContent;

    [SetUp]
    public override void SetUp()
    {
        var testRecordData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName).TestRecordData; 
        if (memoryTarget is null)
        {
            memoryTarget = new MemoryTarget();
            Logger.Instance.AddTarget(memoryTarget);
        }
        else
        {
            memoryTarget.Logs.Clear();
        }

        if (sid is null)
        {
            sid = TimeUtil.GetCurrentTime(testRecordData.SidRecordFormat);
        }
        
        previousTestStartTime = TimeUtil.GetCurrentTime(testRecordData.ApiTimeRecordFormat);
        
        Logger.Instance.AddTarget(memoryTarget);
        base.SetUp();
    }

    [Test]
    [Order(1)]
    public void ProjectCreatesCorrectly()
    {
        var homeForm = new HomeForm();
        var projectDetailsForm = new ProjectDetailsForm();
        var addProjectForm = new AddProjectForm();

        var cookiesData = ConfigManager.Instance.GetConfig().SessionSettings.CookiesData;
        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName);
        var unionReportingApiClient = new UnionReportingApiClient();

        Logger.Instance.Info("Step 1: Get generated token from api according to the variant number");
        var tokenResponse = unionReportingApiClient.GenerateVariantToken(testData.VariantNumber);
        Assert.That(tokenResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Generated token did not response");

        Logger.Instance.Info("Step 2: Check there is a home page, send cookies with page refresh and verify footer variant");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, $"{homeForm.Name} did not load");

        var cookie = CookiesUtility.GetCookie(cookiesData.TokenKey, tokenResponse.Content, cookiesData.Domain, cookiesData.DomainPath, null);
        AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
        AqualityServices.Browser.Refresh();
        Assert.That(homeForm.GetPortalVersion(), Is.EqualTo(testData.VariantNumber), "The portal version did not match");

        Logger.Instance.Info($"Step 3: Open project \"{testData.ProjectData.Name}\", check tests sorted in descending order of date and correspond to the database tests");
        homeForm.ClickProject(testData.ProjectData.Name);
        Assert.That(projectDetailsForm.State.WaitForDisplayed(), Is.True, $"{projectDetailsForm.Name} did not load");

        var testsResponse = unionReportingApiClient.GetProjectTests(testData.ProjectData.Id);
        Assert.That(testsResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Get tests from project: {projectDetailsForm.Name} with id: {testData.ProjectData.Id} did not response");

        var projectTests = projectDetailsForm.TestsTableForm.GetTests();
        Assert.That(projectTests, Is.Ordered.Descending.Using<TestResponse>(
            (x, y) =>
                DateTime.ParseExact(x.StartTime, testData.TestRecordData.TimeRecordFormat, CultureInfo.InvariantCulture)
                    .CompareTo(DateTime.ParseExact(y.StartTime, testData.TestRecordData.TimeRecordFormat, CultureInfo.InvariantCulture))
                ), "Tests are not sorted by date descending");

        foreach (var testResponse in projectTests)
        {
            var testMatch = projectTests.Find(test =>
                test.Name.Equals(testResponse.Name)
                && test.Method.Equals(testResponse.Method)
                && test.Status.Equals(testResponse.Status)
                && test.StartTime.Equals(testResponse.StartTime)
                && test.EndTime.Equals(testResponse.EndTime)
                && test.Duration.Equals(testResponse.Duration)
            );
            
            Assert.That(testMatch, Is.Not.Null, $"Test {testResponse.Name} {testResponse.StartTime} did not exist in database");
        }

        Logger.Instance.Info("Step 4: Go back on the projects page and add new project");
        AqualityServices.Browser.GoBack();
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, $"{homeForm.Name} did not load");

        homeForm.ClickAddButton();
        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.That(addProjectForm.State.WaitForDisplayed(), Is.True, $"{addProjectForm.Name} did not load");

        var projectName = Assembly.GetExecutingAssembly().GetName().Name;
        addProjectForm.EnterProjectName(projectName);
        addProjectForm.ClickSaveProjectButton();
        Assert.That(addProjectForm.WaitForSuccessAlertPresent(), Is.True, $"Success alert in {addProjectForm.Name} did not appeared");

        AqualityServices.Browser.Tabs().Close();
        Assert.That(addProjectForm.State.WaitForNotDisplayed(), Is.True, $"{addProjectForm.Name} did not closed");

        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, $"{homeForm.Name} did not load");

        AqualityServices.Browser.Refresh();
        Assert.That(homeForm.WaitForProjectPresent(projectName), Is.True, $"{projectName} did not appeared after creating");
        createdProjectName = projectName;
    }
    
    [Test]
    [Order(2)]
    public void TestCreatesCorrectly()
    { 
        Assert.Multiple(() =>
        {
            Assert.That(createdProjectName, Is.Not.Null.And.Not.Empty, "Project was not created in previous test - cannot proceed with test creation");
            Assert.That(sid, Is.Not.Null.And.Not.Empty, "SID was not initialized in previous test");
            Assert.That(previousTestName, Is.Not.Null.And.Not.Empty, "Previous test data was not saved");
        });

        var homeForm = new HomeForm();
        var projectDetailsForm = new ProjectDetailsForm();
        var testDetailsForm = new TestDetailsForm();
        var unionReportingApiClient = new UnionReportingApiClient();
        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName);

        Logger.Instance.Info($"Step 5: Go to created project '{createdProjectName}' and add test via API");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, $"{homeForm.Name} did not load");
        
        homeForm.ClickProject(createdProjectName);
        Assert.That(projectDetailsForm.State.WaitForDisplayed(), Is.True, $"{projectDetailsForm.Name} did not load");
        
        var currentPageScreenshot = AqualityServices.Browser.GetScreenshot();
        
        var createTestRequest = new CreateTestRequest
        {
            SID = sid,
            ProjectName = createdProjectName,
            TestName = previousTestName,
            MethodName = previousTestMethodName,
            Environment = environment,
            StartTime = previousTestStartTime,
            Browser = AqualityServices.Browser.BrowserName.ToString(),
        };
        
        var testResponse = unionReportingApiClient.AddTestToProject(createTestRequest);
        Assert.That(testResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to create test via API");
        
        var testId = testResponse.Data;

        var testUpdateRequest = new UpdateTestStatusRequest
        {
            TestId = testId,
            Status = TestStatusUtility.Normalize(previousTestStatus),
            EndTime = previousTestEndTime
        };
        
        var testUpdateResponse = unionReportingApiClient.UpdateTestStatus(testUpdateRequest);
        Assert.That(testUpdateResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to update status test via API");
        
        var logRequest = new AddTestLogRequest
        {
            TestId = testId,
            Content = previousTestLogContent
        };
        var logResponse = unionReportingApiClient.AddTestLog(logRequest);
        Assert.That(logResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to add test logs via API");
        
        var attachmentRequest = new AddTestAttachmentRequest
        {
            TestId = testId,
            Content = currentPageScreenshot,
            ContentType = testData.TestRecordData.ImageContentType
        };
        var attachmentResponse = unionReportingApiClient.AddTestAttachment(attachmentRequest);
        Assert.That(attachmentResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to add screenshot via API");

        var expectedRowTest = new TestResponse
        {
            Duration = TimeUtil.CalculateDuration(createTestRequest.StartTime, testUpdateRequest.EndTime, testData.TestRecordData.ApiTimeRecordFormat, testData.TestRecordData.DurationFormat), 
            Method = createTestRequest.MethodName,
            Name = createTestRequest.TestName,
            StartTime = createTestRequest.StartTime,
            EndTime = testUpdateRequest.EndTime,
            Status = testUpdateRequest.Status
        };
        Assert.That(projectDetailsForm.TestsTableForm.WaitForTestPresent(expectedRowTest), Is.True, $"Test {expectedRowTest.Name} did not appear");

        Logger.Instance.Info("Step 6: Go to test details page and verify all fields");
        projectDetailsForm.TestsTableForm.ClickShowTest(expectedRowTest);
        Assert.That(testDetailsForm.State.WaitForDisplayed(), Is.True, $"{testDetailsForm.Name} did not load");
       
        var expectedTestDetails = new TestDetails
        {
            ProjectName = createdProjectName,
            TestName = previousTestName,
            MethodName = previousTestMethodName,
            Status = previousTestStatus,
            StartTime = previousTestStartTime,
            EndTime = previousTestEndTime,
            Duration = TimeUtil.CalculateDuration(previousTestStartTime, previousTestEndTime, testData.TestRecordData.ApiTimeRecordFormat, testData.TestRecordData.DurationFormat),
            Environment = environment,
            Logs = previousTestLogContent,
            Screenshot = currentPageScreenshot
        };
        var testDetails = testDetailsForm.GetTestDetails();
        Assert.That(testDetails, Is.EqualTo(expectedTestDetails), "Test details do not match expected values");
    }
    
    [TearDown]
    public override void TearDown()
    {
        var testRecordData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName).TestRecordData;
        var result = TestContext.CurrentContext.Result.Outcome.Status.ToString();

        Logger.Instance.Info($"[END TEST] {TestContext.CurrentContext.Test.MethodName} with result: {result}{Environment.NewLine}");

        previousTestName = TestContext.CurrentContext.Test.ClassName;
        previousTestMethodName = TestContext.CurrentContext.Test.MethodName;
        previousTestStatus = result;
        environment = Environment.MachineName;
        previousTestEndTime = TimeUtil.GetCurrentTime(testRecordData.ApiTimeRecordFormat);
        previousTestLogContent = string.Join(Environment.NewLine, memoryTarget.Logs);
        
        Logger.Instance.RemoveTarget(memoryTarget);
        memoryTarget.Dispose();
        AqualityServices.Browser.Quit();
    }
}