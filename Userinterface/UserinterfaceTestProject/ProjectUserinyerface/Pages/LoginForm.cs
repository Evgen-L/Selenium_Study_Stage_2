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

    public void EnterRandomUserData(int emailLength, int domainLength, int passwordLength, int minPasswordLength)
    {
       var emailText = GetRandomEmailText(emailLength);
       EnterEmail(emailText, domainLength);
       EnterPassword(emailText, passwordLength, minPasswordLength);
       AcceptTermsConditions();
    }

    private void EnterEmail(string email, int domainLength)
    {
        emailField.ClearAndType(email);
        domainNameField.ClearAndType(RandomUtility.GenerateText(domainLength));
        SelectRandomTopLevelDomain();
    }
    
    private void EnterPassword(string email, int passwordLength, int minPasswordLength)
    {
        passwordField.ClearAndType(RandomUtility.GetRandomPassword(email, passwordLength, minPasswordLength));
    }

    private string GetRandomEmailText(int length)
    {
        return RandomUtility.GenerateText(length);
    }

    private void SelectRandomTopLevelDomain()
    {
        dropdownOpener.Click();
        
        var options = ElementFactory.FindElements<ILabel>(By.XPath(DomainOptionLocator));
        var randomIndex = RandomUtility.Next(options.Count);
        var randomOption = options[randomIndex];
        randomOption.Click();
    }

    private void AcceptTermsConditions()
    {
        acceptTermsConditionsCheckBox.Click();
    }

    public void ClickNext()
    {
        navigationForm.ClickNext();
    }
}