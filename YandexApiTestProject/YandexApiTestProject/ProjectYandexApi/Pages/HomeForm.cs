using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class HomeForm : Form
{
    private const string LoginButtonLocator = "//a[@id='header-login-button']";
    private readonly IButton loginButton = ElementFactory.GetButton(By.XPath(LoginButtonLocator), "Login");

    public HomeForm() : base(
        locator: By.XPath(LoginButtonLocator),
        name: "Home Form"
    ) { }

    public void ClickLogin()
    {
        loginButton.Click();
    }
}