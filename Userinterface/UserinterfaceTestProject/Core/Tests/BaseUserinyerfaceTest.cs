using Aquality.Selenium.Browsers;

namespace Userinterface.Core.Tests;

public class BaseUserinyerfaceTest
{
    [SetUp]
    public void SetUp()
    {
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(ConfigManager.Instance.GetConfig().SessionSettings.HomeUrl);
    }

    [TearDown]
    public void TearDown()
    {
        AqualityServices.Browser.Quit();
    }
}