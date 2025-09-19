using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class CookiesForm : Form
{
    private readonly IButton _acceptCookiesButton = ElementFactory.GetButton(By.XPath("//*[@class='cookies']//button[contains(text(), 'Not really, no')]"), "Not really, no");
    
    public CookiesForm() : base(
        locator: By.XPath("//*[@class='cookies']"),
        name: "Cookies Form"
    ) { }

    public void AcceptCookies()
    {
        _acceptCookiesButton.Click();
    }
}