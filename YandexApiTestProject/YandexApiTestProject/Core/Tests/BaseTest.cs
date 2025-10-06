using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;

namespace YandexApiTestProject.Core.Tests;

public class BaseTest
{
    [SetUp]
    public void SetUp()
    {
        Logger.Instance.Info($"[START TEST] {TestContext.CurrentContext.Test.Name}");
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl);
    }

    [TearDown]
    public void TearDown()
    {
        AqualityServices.Browser.Quit();
        Logger.Instance.Info($"[END TEST] {TestContext.CurrentContext.Test.Name}{Environment.NewLine}");
    }
}