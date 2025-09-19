using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class HomeForm : Form
{
    private readonly ILink _goPlayLink = ElementFactory.GetLink(By.XPath("//a[@class='start__link']"), "Here");
    
    public HomeForm() : base(
        locator: By.XPath("//*[@class='start__button']"),
        name: "Home Form"
    ) { }

    public void ClickHereToPlay()
    {
        _goPlayLink.Click();
    }
}