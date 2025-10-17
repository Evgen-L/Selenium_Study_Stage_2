using System.Text.RegularExpressions;
using Aquality.Selenium.Browsers;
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
    private const int VersionNumberIndex = 2;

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
        
        return int.Parse(match.Groups[VersionNumberIndex].Value);
    }

    public bool WaitForProjectPresent(string projectName)
    {
        return AqualityServices.ConditionalWait.WaitFor(_ =>
        {
            try
            {
                return GetProjectLink(projectName);
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        }) != null;
    }
    
    public void ClickProject(string projectName)
    {
        var projectLink = GetProjectLink(projectName);
        projectLink.Click();
    }

    private ILink GetProjectLink(string projectName)
    {
        var projectLocator = string.Format(ProjectLocator, projectName);
        return ElementFactory.GetLink(By.XPath(projectLocator), projectName);
    }
}