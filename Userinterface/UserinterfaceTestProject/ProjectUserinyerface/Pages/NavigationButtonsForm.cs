using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class NavigationButtonsForm : Form
{
    private readonly ILink _nextLink = ElementFactory.GetLink(By.XPath("//a[contains(text(), 'Next')]"), "Next");
    private readonly IButton _cancelButton = ElementFactory.GetButton(By.XPath("//button[contains(text(), 'Cancel')]"), "Reset");
    private readonly ILink _resetLink = ElementFactory.GetLink(By.XPath("//a[contains(text(), 'Reset')]"), "Reset");
    
    public NavigationButtonsForm() : base(
        locator: By.XPath("//*[@class='login-form__section align align--fluid align--even']"),
        name: "Navigation Buttons"
    ) { }

    public void ClickNext()
    {
        _nextLink.Click();
    }
}