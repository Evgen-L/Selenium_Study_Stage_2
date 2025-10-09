using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class DiskForm : Form
{
    private const string FindFileLocator = "//*[contains(@class, 'clamped-text') and text()='{0}']/ancestor::*[contains(@class, 'listing-item_theme_tile')]";
    
    private IButton trashButton = ElementFactory.GetButton(By.XPath("//*[@id='/trash']"), "Trash");
    
    public DiskForm() : base(
        locator: By.XPath("//*[contains(@class, 'ServiceHeader__IproV')]"),
        name: "Disk Home Form"
    ) { }
    
    public string GetFileElementDisplayName(string fileName)
    {
        return GetFileElement(fileName).GetText();
    }

    public bool WaitForFileElementDisplay(string fileName)
    {
        return AqualityServices.ConditionalWait.WaitFor(() => GetFileElement(fileName).State.IsDisplayed);
    }
    
    public bool WaitForFileElementDisappear(string fileName)
    {
        return AqualityServices.ConditionalWait.WaitFor(() => !WaitForFileElementDisplay(fileName));
    }

    private ILabel GetFileElement(string fileName)
    {
        var fileLocator = By.XPath(string.Format(FindFileLocator, fileName));
        return ElementFactory.GetLabel(fileLocator, $"File {fileName}");
    }
    
    public void OpenFile(string fileName)
    {
        var fileElement = GetFileElement(fileName);
        new Actions(AqualityServices.Browser.Driver)
            .DoubleClick(fileElement.GetElement())
            .Perform();
    }

    public void DragFileToTrash(string fileName)
    {
        var fileElement = GetFileElement(fileName);
    
        new Actions(AqualityServices.Browser.Driver)
            .DragAndDrop(fileElement.GetElement(), trashButton.GetElement())
            .Perform();
    }
    
    public string GetFileExtension(string fileName)
    {
        var fileText = GetFileElement(fileName).Text;
        return Path.GetExtension(fileText);
    }
}