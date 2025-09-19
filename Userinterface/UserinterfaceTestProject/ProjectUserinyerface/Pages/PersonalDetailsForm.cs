using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class PersonalDetailsForm : Form
{
    public PersonalDetailsForm() : base(
        locator: By.XPath("//*[@class='personal-details']"),
        name: "Personal Details Form"
    ) { }
}