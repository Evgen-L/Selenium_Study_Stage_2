using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Tests;
using Userinterface.ProjectUserinyerface.Pages;

namespace Userinterface.ProjectUserinyerface.Tests;

public class CloseHelpFormTest : BaseUserinyerfaceTest
{
    [Test]
    public void ShouldBeAbleToCloseHelpForm()
    {
        var homeForm = new HomeForm();
        var loginForm = new LoginForm();
        var helpForm = new HelpForm();

        Logger.Instance.Info("Step 1: Open Home Page");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, "Home form did not load");
        
        homeForm.ClickHereToPlay();
        Assert.That(loginForm.State.WaitForDisplayed(), Is.True, "Login form did not load");
        
        Logger.Instance.Info("Step 2: Closing help form");
        Assert.That(helpForm.State.WaitForDisplayed(), Is.True, "Help form did not appeared");
        
        helpForm.Close();
        Assert.That(helpForm.State.WaitForNotDisplayed(), Is.True, "Help form did not disappeared");
    }
}