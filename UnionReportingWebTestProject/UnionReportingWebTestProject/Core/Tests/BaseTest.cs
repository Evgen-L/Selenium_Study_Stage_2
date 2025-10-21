using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using UnionReportingWebTestProject.Core.Utils;

namespace UnionReportingWebTestProject.Core.Tests;

public class BaseTest
{
    [SetUp]
    public virtual void SetUp()
    {
        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(AuthorizeHomeLinkUtility.ConstructLink());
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