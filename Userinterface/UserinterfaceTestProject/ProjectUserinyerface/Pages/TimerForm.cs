using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Userinterface.ProjectUserinyerface.Pages;

public class TimerForm : Form
{
   private const string TimerLocator = "//*[@class='view__row']/*[contains(@class, 'timer')]";
   private readonly ILabel timer = ElementFactory.GetLabel(By.XPath(TimerLocator), "Session Timer");
    
    public TimerForm() : base(
        locator: By.XPath(TimerLocator),
        name: "Timer Row"
    ) { }

    public string GetTextTimer()
    {
        return timer.Text;
    }
}