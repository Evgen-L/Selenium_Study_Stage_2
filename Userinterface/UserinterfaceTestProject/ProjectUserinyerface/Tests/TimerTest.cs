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

        Assert.That(homeForm.State.IsDisplayed, Is.True, "Home form did not load");
        
        Logger.Instance.Info("Step 1: Clicking NEXT");
        homeForm.ClickHereToPlay();
        Assert.That(loginForm.State.IsDisplayed, Is.True, "Login form did not load");
        
        Logger.Instance.Info("Step 2: Check Timer value");
        Assert.That(timerForm.State.IsDisplayed, Is.True, "Timer form did not load");
        
        var expectedTime = TimeSpan.Parse("00:00:00");//подцепить из конфига
        var realTime = TimeSpan.Parse(timerForm.GetTextTimer());
        Assert.That(realTime, Is.EqualTo(expectedTime), $"Timer value doesn't equal to expected {expectedTime.ToString()} time");
    }
}