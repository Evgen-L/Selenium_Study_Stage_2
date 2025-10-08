using Aquality.Selenium.Core.Logging;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class LoginForm : Form
{
    private readonly ITextBox loginTextBox = ElementFactory.GetTextBox(By.XPath("//input[@id='passp-field-login']"), "Login");
    private readonly IButton loginButton = ElementFactory.GetButton(By.XPath("//button[@id='passp:sign-in']"), "Login");
    
    public LoginForm() : base(
        locator: By.XPath("//*[@class='passp-page']"),
        name: "Login Form"
    ) { }

    public void EnterLogin(string login)
    {
        loginTextBox.ClearAndType(login);
    }

    public void ClickLogin()
    {
        Logger.Instance.Info("Please complete 2-factor authentication manually for further automated testing");
        loginButton.Click();
    }
}