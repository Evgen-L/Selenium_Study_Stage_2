using System.Text.RegularExpressions;
using Aquality.Selenium.Core.Logging;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class HomeForm : Form
{
    private const string AddProjectButtonLocator = "//*[normalize-space(text())='+Add']";
    private const string ProjectLocator = "//*[@class='list-group-item' and text() = '{0}']";
    private readonly IButton addProjectButton = ElementFactory.GetButton(By.XPath(AddProjectButtonLocator), "Add Project");
    private readonly ILabel footerLabel = ElementFactory.GetLabel(By.XPath("//*[contains(@class, 'footer-text')]"), "Footer");

    private const string FooterTextPattern = @"(\D*)(\d*)";
    private const int VERSION_INDEX = 2;

    public HomeForm() : base
    (
        locator: By.XPath(AddProjectButtonLocator),
        name: "Home Form"
    ) { }

    public void ClickAddButton()
    {
        addProjectButton.Click();
    }

    public int GetPortalVersion()
    {
        Logger.Instance.Debug($"[{GetType().Name}]");
        var match = Regex.Match(footerLabel.GetText(), FooterTextPattern);

        if (!match.Success)
        {
            Logger.Instance.Error($"[{GetType().Name}] Failed to find portal version during regex match");
            throw new FormatException("Footer text does not contain version number");  
        }
        
        return int.Parse(match.Groups[VERSION_INDEX].Value);
    }

    public void ClickProject(string projectName)
    {
        var projectLocator = string.Format(ProjectLocator, projectName);
        var projectLink = ElementFactory.GetLink(By.XPath(projectLocator), projectName);
        projectLink.Click();
    }
}