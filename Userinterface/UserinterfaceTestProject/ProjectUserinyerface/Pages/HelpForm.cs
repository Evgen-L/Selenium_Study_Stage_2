using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class HelpForm : Form
{
    private readonly IButton _closeButton = ElementFactory.GetButton(By.XPath("//*[@class='discrete']"), "Send to bottom");
    
    public HelpForm() : base(
        locator: By.XPath("//*[@class='help-form']"),
        name: "Help Form"
    ) { }

    public void Close()
    {
        _closeButton.Click();
    }
}