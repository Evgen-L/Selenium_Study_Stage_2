using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class TextFileViewForm : Form
{
    private const string FileTitleLocator = "//*[contains(@class, 'title_')]";
    
    private readonly ILabel fileTitle = ElementFactory.GetLabel(By.XPath(FileTitleLocator), "File Title");
    private readonly ILabel fileContent = ElementFactory.GetLabel(By.XPath("//*[contains(@class, 'js-doc-page')]"), "File Content");

    public TextFileViewForm() : base(
        locator: By.XPath(FileTitleLocator),
        name: "Text File View Form"
    ) { }

    public string GetFileName()
    {
        return fileTitle.Text;
    }

    public string GetFileContent()
    {
        return fileContent.Text;
    }
}