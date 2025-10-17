using System.Globalization;
using System.Net;
using System.Reflection;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using UnionReportingWebTestProject.Core;
using UnionReportingWebTestProject.Core.Tests;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models.TestData;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Repositories;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Utils;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Tests;

public class ProjectCreationTest : BaseTest
{
    [Test]
    [Order(1)]
    public void CreateProjectWorksCorrectly()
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
                    .CompareTo(DateTime.ParseExact(y.StartTime, testData.TestRecordData.TimeRecordFormat, CultureInfo.InvariantCulture))), "Tests are not sorted by date descending");
        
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
        Logger.Instance.Info($"Current URL: {AqualityServices.Browser.CurrentUrl}");
        Logger.Instance.Info($"HomeForm displayed: {homeForm.State.IsDisplayed}");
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
        TestSessionContext.CreatedProjectName = projectName;
    }
}