using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class HelpForm : Form
{
    private readonly IButton closeButton = ElementFactory.GetButton(By.XPath("//*[@class='discrete']"), "Send to bottom");
    
    public HelpForm() : base(
        locator: By.XPath("//*[contains(@class, 'chevron-up')]"),
        name: "Help Form"
    ) { }

    public void Close()
    {
        closeButton.Click();
    }
}