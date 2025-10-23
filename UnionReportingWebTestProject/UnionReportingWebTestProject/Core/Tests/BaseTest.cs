using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Configs;

namespace UnionReportingWebTestProject.Core.Tests;

public class BaseTest
{
    [SetUp]
    public virtual void SetUp()
    {
        var accessData = ConfigManager.Config.SessionSettings.AccessData;
        
        Assert.Multiple(() =>
        {
            Assert.That(accessData.Login, Is.Not.Null, "The \"Login\" value is not specified in the configuration data.");
            Assert.That(accessData.Password, Is.Not.Null, "The \"Password\" value is not specified in the configuration data.");
        });

        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(AuthorizeHomePage.ConstructLink(accessData.Login, accessData.Password));
    }

    [TearDown]
    public virtual void TearDown()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var result = TestContext.CurrentContext.Result.Outcome.Status.ToString();
        
        Logger.Instance.Info($"[END TEST] {testName} with result: {result}{Environment.NewLine}");
        
        AqualityServices.Browser.Quit();
    }
}