using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using Userinterface.Core.Utils;

namespace Userinterface.ProjectUserinyerface.Pages;

public class LoginForm : Form
{
    private readonly ITextBox passwordField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Choose Password']"), "Choose Password"); 
    private readonly ITextBox emailField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Your email']"), "Your Email"); 
    private readonly ITextBox domainNameField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Domain']"), "Domain");
    private readonly IButton dropdownOpener = ElementFactory.GetButton(By.XPath("//*[@class='dropdown__opener']"), "Dropdown Opener");
    private readonly ICheckBox acceptTermsConditionsCheckBox = ElementFactory.GetCheckBox(By.XPath("//*[@class='checkbox__box']"), "Accept Terms Conditions");
    
    private const string DomainOptionLocator = "//*[contains(@class, 'dropdown__list-item') and text() != 'other']";
    
    private NavigationButtonsForm navigationForm = new();
    
    public LoginForm() : base(
        locator: By.XPath("//*[@class='login-form']"),
        name: "Login Form"
    ) { }

    public void EnterUserData(string email, string domain, string password)
    {
       emailField.ClearAndType(email);
       domainNameField.ClearAndType(domain);
       passwordField.ClearAndType(password);
    }

    public void SelectRandomTopLevelDomain()
    {
        dropdownOpener.Click();
        
        var options = ElementFactory.FindElements<ILabel>(By.XPath(DomainOptionLocator));
        var randomIndex = RandomUtility.Next(options.Count);
        var randomOption = options[randomIndex];
        randomOption.Click();
    }

    public void AcceptTermsConditions()
    {
        acceptTermsConditionsCheckBox.Click();
    }

    public void ClickNext()
    {
        navigationForm.ClickNext();
    }
}