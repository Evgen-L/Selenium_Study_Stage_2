using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class CookiesForm : Form
{
    private readonly IButton _acceptCookiesButton = ElementFactory.GetButton(By.XPath("//*[@class='cookies']//*[@class='button button--solid button--transparent']"), "Not really, no");
    
    public CookiesForm() : base(
        locator: By.XPath("//*[@class='cookies']"),
        name: "Cookies Form"
    ) { }

    public void AcceptCookies()
    {
        _acceptCookiesButton.Click();
    }
}