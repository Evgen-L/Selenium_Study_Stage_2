using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Tests;
using Userinterface.ProjectUserinyerface.Pages;

namespace Userinterface.ProjectUserinyerface.Tests;

public class CookiesAcceptTest : BaseUserinyerfaceTest
{
    [Test]
    public void Should_Be_Able_To_Accept_Cookies()
    {
        var homeForm = new HomeForm();
        var loginForm = new LoginForm();
        var cookiesForm = new CookiesForm();

        Logger.Instance.Info("Step 1: Open Home Page");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, "Home form did not load");
        
        homeForm.ClickHereToPlay();
        Assert.That(loginForm.State.WaitForDisplayed(), Is.True, "Login form did not load");
        
        Logger.Instance.Info("Step 2: Accepting cookies");
        Assert.That(cookiesForm.State.WaitForDisplayed(), Is.True, "Cookies form did not appeared");
        
        cookiesForm.AcceptCookies();
        Assert.That(cookiesForm.State.WaitForNotDisplayed(), Is.True, "Cookies form did not disappeared");
    }
}