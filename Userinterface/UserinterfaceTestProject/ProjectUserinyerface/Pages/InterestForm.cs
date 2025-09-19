using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using Userinterface.Core;
using WindowsInput;

namespace Userinterface.ProjectUserinyerface.Pages;

public class InterestForm : Form
{
    private readonly IButton _uploadButton = ElementFactory.GetButton(
        By.XPath("//a[@class='avatar-and-interests__upload-button']"), "Upload");

    private ICheckBox _unselectAll => ElementFactory.GetCheckBox(
        By.XPath("//*[@for='interest_unselectall']"),
        "Unselect All");

    private IList<ICheckBox> _interests => ElementFactory.FindElements<ICheckBox>(
        By.XPath("//*[contains(@for,'interest_')]"),
        "Interests");
    
    private IButton _nextButton => ElementFactory.GetButton(
        By.XPath("//*[@class='button button--stroked button--white button--fluid']"),
        "Next");

    public InterestForm() : base(
        locator: By.XPath("//*[@class='avatar-and-interests__interests-list']"),
        name: "Avatar and Interests Page"
    ) { }

    public void UploadAvatar(string filePath)
    {
        _uploadButton.Click();
        
        Thread.Sleep(ConfigManager.Instance.GetConfig().SessionSettings.WaitOpenFileDialogMilliSecondsTime);

        var simulator = new InputSimulator();
        simulator.Keyboard.TextEntry(filePath);
        simulator.Keyboard.KeyPress(VirtualKeyCode.RETURN);
    }

    public void ChooseRandomInterests(int count)
    {
        _unselectAll.Check();

        var random = new Random();
        var available = _interests
            .Where(i => !i.GetAttribute("id").Contains("selectall"))
            .Where(i => !i.GetAttribute("id").Contains("unselectall"))
            .OrderBy(_ => random.Next())
            .Take(count);

        foreach (var interest in available)
        {
            interest.Click();
        }
    }

    public void ClickNext()
    {
        _nextButton.Click();
    }
}