using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using Userinterface.Core;

namespace Userinterface.ProjectUserinyerface.Pages;

public class HelpForm : Form
{
    private readonly IButton _closeButton = ElementFactory.GetButton(By.XPath("//*[@class='discrete']"), "Send to bottom");
    private const string HiddenFormLocator = "//*[@class='help-form is-hidden']";
    
    public HelpForm() : base(
        locator: By.XPath("//*[@class='help-form']"),
        name: "Help Form"
    ) { }

    public void Close()
    {
        _closeButton.Click();
    }
    
    public bool WaitForClosed()
    {
        return AqualityServices.ConditionalWait.WaitFor(() =>
        {
            var positionBefore = AqualityServices.Browser.Driver.FindElement(By.XPath(HiddenFormLocator)).Location.Y;
            Thread.Sleep(ConfigManager.Instance.GetConfig().SessionSettings.CheckHelpFormPositionsMilliSecondsDelay);
            var positionAfter = AqualityServices.Browser.Driver.FindElement(By.XPath(HiddenFormLocator)).Location.Y;

            return positionBefore == positionAfter;
        }, TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().SessionSettings.WaitHelpFormHideSecondsTime));
    }
}