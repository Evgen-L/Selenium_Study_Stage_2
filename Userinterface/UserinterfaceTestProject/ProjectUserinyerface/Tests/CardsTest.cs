using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Tests;
using Userinterface.ProjectUserinyerface.Pages;

namespace Userinterface.ProjectUserinyerface.Tests;

public class CardsTest : BaseUserinyerfaceTest
{
    [Test]
    public void Should_Be_Able_To_Complete_Cards()
    {
        var homeForm = new HomeForm();
        var loginForm = new LoginForm();
        var testData = TestDataManager.GetTestData();

        Assert.That(homeForm.State.IsDisplayed, Is.True, "Home form did not load");
        
        Logger.Instance.Info("Step 1: Clicking NEXT");
        homeForm.ClickHereToPlay();
        Assert.That(loginForm.State.IsDisplayed, Is.True, "Login form did not load");
        
        Logger.Instance.Info("Step 2: Fill Login Form with random user data");
        loginForm.EnterRandomUserData(testData.LoginFormSettings.EmailLength, testData.LoginFormSettings.DomainLength, testData.LoginFormSettings.PasswordLength, testData.LoginFormSettings.MinPasswordLength);
        loginForm.ClickNext();
    }
}