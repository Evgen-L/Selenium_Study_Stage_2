using Aquality.Selenium.Core.Logging;
using Userinterface.Core.Tests;
using Userinterface.ProjectUserinyerface.Pages;

namespace Userinterface.ProjectUserinyerface.Tests;

public class TimerTest : BaseUserinyerfaceTest
{
    [Test]
    public void Value_Should_Be_Equal_To_Expected()
    {
        var homeForm = new HomeForm();
        var loginForm = new LoginForm();
        var timerForm = new TimerForm();
        var testData = TestDataManager.GetTestData();

        Logger.Instance.Info("Step 1: Open Home Page");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, "Home form did not load");
        
        homeForm.ClickHereToPlay();
        Assert.That(loginForm.State.WaitForDisplayed(), Is.True, "Login form did not load");
        
        Logger.Instance.Info("Step 2: Check Timer value");
        Assert.That(timerForm.State.WaitForDisplayed(), Is.True, "Timer form did not load");
        
        var expectedTime = TimeSpan.Parse(testData.TimerSettings.ExpectedTimerValue);
        var realTime = TimeSpan.Parse(timerForm.GetTextTimer());
        Assert.That(realTime, Is.EqualTo(expectedTime), $"Timer value doesn't equal to expected {expectedTime.ToString()} time");
    }
}