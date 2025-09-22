using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using Userinterface.Core;
using WindowsInput;

namespace Userinterface.ProjectUserinyerface.Pages;

public class InterestForm : Form
{
    private readonly IButton uploadButton = ElementFactory.GetButton(By.XPath("//a[@class='avatar-and-interests__upload-button']"), "Upload");
    private ICheckBox unselectAll => ElementFactory.GetCheckBox(By.XPath("//*[@for='interest_unselectall']"), "Unselect All");
    private IList<ICheckBox> interests => ElementFactory.FindElements<ICheckBox>(By.XPath("//*[contains(@for,'interest_')]"), "Interests");
    private IButton nextButton => ElementFactory.GetButton(By.XPath("//*[@class='button button--stroked button--white button--fluid']"), "Next");
    
    private const string IdAttribute = "id";
    private const string SelectAllId = "selectall";
    private const string UnselectAllId = "unselectall";

    public InterestForm() : base(
        locator: By.XPath("//*[@class='avatar-and-interests__interests-list']"),
        name: "Interests Form"
    ) { }

    public void UploadAvatar(string filePath)
    {
        uploadButton.Click();
        
        Thread.Sleep(ConfigManager.Instance.GetConfig().SessionSettings.WaitOpenFileDialogMilliSecondsTime);

        var simulator = new InputSimulator();
        simulator.Keyboard.TextEntry(filePath);
        simulator.Keyboard.KeyPress(VirtualKeyCode.RETURN);
    }

    public void ChooseRandomInterests(int count)
    {
        unselectAll.Check();

        var random = new Random();
        var available = interests
            .Where(i => !i.GetAttribute(IdAttribute).Contains(SelectAllId))
            .Where(i => !i.GetAttribute(IdAttribute).Contains(UnselectAllId))
            .OrderBy(_ => random.Next())
            .Take(count);

        foreach (var interest in available)
        {
            interest.Click();
        }
    }

    public void ClickNext()
    {
        nextButton.Click();
    }
}