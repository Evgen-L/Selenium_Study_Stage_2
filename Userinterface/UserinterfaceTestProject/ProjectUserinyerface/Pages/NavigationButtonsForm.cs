using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class NavigationButtonsForm : Form
{
    private const string NextLinkLocator = "//a[contains(text(), 'Next')]";
    private readonly ILink _nextLink = ElementFactory.GetLink(By.XPath(NextLinkLocator), "Next");
    
    public NavigationButtonsForm() : base(
        locator: By.XPath(NextLinkLocator),
        name: "Navigation Buttons Form"
    ) { }

    public void ClickNext()
    {
        _nextLink.Click();
    }
}