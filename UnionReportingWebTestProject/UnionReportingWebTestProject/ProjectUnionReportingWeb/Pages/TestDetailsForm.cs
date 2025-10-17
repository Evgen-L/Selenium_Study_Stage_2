using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class TestDetailsForm : Form
{
    private readonly ILabel screenshotImage = ElementFactory.GetLabel(By.XPath("//img[@class='thumbnail']"), "Screenshot");
    private readonly ILabel logsLabel = ElementFactory.GetLabel(By.XPath("//*[contains(@class, 'panel-heading') and text()='Logs']/following-sibling::table//tr/td"), "Logs");
    
    private const string TestAttributeLocator = "//*[@class='list-group-item-heading' and text()='{0}']/following-sibling::*[@class='list-group-item-text']";
    private const string TimeItemsLocator = "//*[@class='list-group-item-heading' and text()='Time info']/following-sibling::*[@class='list-group-item-text']";

    private const string ProjectNameAttribute = "Project name";
    private const string TestNameAttribute = "Test name";
    private const string TestMethodNameAttribute = "Test method name";
    private const string StatusAttribute = "Status";
    private const string EnvironmentAttribute = "Environment";
    
    private const string StartTimePrefix = "Start time";
    private const string EndTimePrefix = "End time";
    private const string DurationPrefix = "Duration (H:m:s.S)";

    private const string SrcAttribute = "src";
    private const string DataImagePrefix = "data:image";
    private const string CommaSeparator = ",";
    private const int Base64DataIndex = 1;

    public TestDetailsForm() : base
    (
        locator: By.XPath("//*[contains(@class, 'panel-default')]"),
        name: "Test Details Form"
    ) { }

    public TestDetails GetTestDetails()
    {
        return new TestDetails
        {
            ProjectName = GetAttributeValue(ProjectNameAttribute),
            TestName = GetAttributeValue(TestNameAttribute),
            MethodName = GetAttributeValue(TestMethodNameAttribute),
            Status = GetAttributeValue(StatusAttribute),
            StartTime = GetTimeInfo(StartTimePrefix),
            EndTime = GetTimeInfo(EndTimePrefix),
            Duration = GetTimeInfo(DurationPrefix),
            Environment = GetAttributeValue(EnvironmentAttribute),
            Logs = GetLogsText(),
            Screenshot = GetScreenshotBytes()
        };
    }

    private byte[] GetScreenshotBytes()
    {
        var srcAttribute = screenshotImage.GetAttribute(SrcAttribute);

        if (srcAttribute.StartsWith(DataImagePrefix))
        {
            var base64Data = srcAttribute.Split(CommaSeparator)[Base64DataIndex];
            return Convert.FromBase64String(base64Data);
        }

        return [];
    }

    private string GetLogsText()
    {
        return logsLabel.Text;
    }

    private string GetAttributeValue(string attributeName)
    {
        var locator = string.Format(TestAttributeLocator, attributeName);
        return ElementFactory.GetLabel(By.XPath(locator), attributeName).Text.Trim();
    }

    private string GetTimeInfo(string timePrefix)
    {
        var timeElements = ElementFactory.FindElements<ILabel>(By.XPath(TimeItemsLocator), "Time Info Items");
    
        foreach (var timeElement in timeElements)
        {
            var line = timeElement.Text;
            if (line.Contains(timePrefix))
            {
                return line.Replace($"{timePrefix}:", string.Empty).Trim();
            }
        }
    
        return string.Empty;
    }
}