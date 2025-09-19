using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class HurryUpForm : Form
{
    private readonly IButton _closeButton = ElementFactory.GetButton(By.XPath("//*[@class='modal__close-copyright']"), "Close");
    
    public HurryUpForm() : base(
        locator: By.XPath("//*[@class='modal']"),
        name: "Hurry Up Popup"
    ) { }

    public void Close()
    {
        _closeButton.Click();
    }
}