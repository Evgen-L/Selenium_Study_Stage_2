using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using Userinterface.Core.Extensions;
using Userinterface.Core.Utils;
using Userinterface.ProjectUserinyerface.Models;

namespace Userinterface.ProjectUserinyerface.Pages;

public class LoginForm : Form
{
    private readonly ITextBox _passwordField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Choose Password']"), "Choose Password"); 
    private readonly ITextBox _emailField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Your email']"), "Your Email"); 
    private readonly ITextBox _domainNameField = ElementFactory.GetTextBox(By.XPath("//input[@placeholder='Domain']"), "Domain");
    private readonly IButton _dropdownOpener = ElementFactory.GetButton(By.XPath("//*[@class='dropdown__opener']"), "Dropdown Opener");
    private readonly ICheckBox _acceptTermsConditionsCheckBox = ElementFactory.GetCheckBox(By.XPath("//*[@class='checkbox__box']"), "Accept Terms Conditions");
    
    private const string DomainOptionLocator = "//*[contains(@class, 'dropdown__list-item') and text() != 'other']";
    
    private NavigationButtonsForm _navigationForm = new();
    
    public LoginForm() : base(
        locator: By.XPath("//*[@class='login-form']"),
        name: "Login Form"
    ) { }

    public void EnterRandomUserData(int emailLength, int domainLength, int passwordLength, int minPasswordLength)
    {
       var emailText = GetRandomEmailText(emailLength);
       EnterEmail(emailText, domainLength);
       EnterPassword(emailText, passwordLength, minPasswordLength);
       AcceptTermsConditions();
    }

    private void EnterEmail(string email, int domainLength)
    {
        _emailField.ClearAndType(email);
        _domainNameField.ClearAndType(RandomUtility.GenerateText(domainLength));
        SelectRandomTopLevelDomain();
    }
    
    private void EnterPassword(string email, int passwordLength, int minPasswordLength)
    {
        _passwordField.ClearAndType(RandomUtility.GetRandomPassword(email, passwordLength, minPasswordLength));
    }

    private string GetRandomEmailText(int length)
    {
        return RandomUtility.GenerateText(length);
    }

    private void SelectRandomTopLevelDomain()
    {
        _dropdownOpener.Click();
        
        var options = ElementFactory.FindElements<ILabel>(By.XPath(DomainOptionLocator));
        var randomIndex = RandomUtility.Next(0, options.Count);
        var randomOption = options[randomIndex];
        randomOption.Click();
    }

    private void AcceptTermsConditions()
    {
        _acceptTermsConditionsCheckBox.Click();
    }

    public void ClickNext()
    {
        _navigationForm.ClickNext();
    }
}