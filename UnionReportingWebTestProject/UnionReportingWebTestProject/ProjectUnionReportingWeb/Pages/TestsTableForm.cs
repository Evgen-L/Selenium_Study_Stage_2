using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class TestsTableForm : Form
{
    private readonly By CellLocator = By.XPath("/td");
    private const string ShowLinkLocator = "//a[text()='{0}']";
    private const string FindRowTestsLocator = "//table[@id='allTests']//tr[td]";

    private readonly IList<ILabel> findTestElements = ElementFactory.FindElements<ILabel>(By.XPath(FindRowTestsLocator), "Tests");

    private const int NameIndex = 0;
    private const int MethodIndex = 1;
    private const int StatusIndex = 2;
    private const int StartTimeIndex = 3;
    private const int EndTimeIndex = 4;
    private const int DurationIndex = 5;

    public TestsTableForm() : base
    (
        locator: By.XPath("//*[@id='allTests']"),
        name: "Tests Table Form"
    ) { }

    public void ClickShowTest(TestResponse test)
    {
        var locator = By.XPath(string.Format(ShowLinkLocator, test.Name));
        var testLink = ElementFactory.GetLink(locator, $"Test {test.Name} Details Link");
        testLink.Click();
    }

    public List<TestResponse> GetTests()
    {
        var testModelList = new List<TestResponse>();

        foreach (var testRow in findTestElements)
        {
            var cells = testRow.FindChildElements<ILabel>(CellLocator);
            testModelList.Add(new TestResponse
                {
                    Name = cells[NameIndex]?.Text,
                    Method = cells[MethodIndex]?.Text,
                    Status = TestStatusUtility.Normalize(cells[StatusIndex]?.Text),
                    StartTime = cells[StartTimeIndex]?.Text,
                    EndTime = cells[EndTimeIndex]?.Text,
                    Duration = cells[DurationIndex]?.Text,    
                }
            );
        }
        
        return testModelList;
    }

    public bool WaitForTestPresent(TestResponse test)
    {
        return AqualityServices.ConditionalWait.WaitFor(() => FindTestRow(test) != null);
    }

    private ILabel FindTestRow(TestResponse test)
    {
        var currentTestElements = ElementFactory.FindElements<ILabel>(By.XPath(FindRowTestsLocator), "Tests");
        
        foreach (var testRow in currentTestElements)
        {
            var cells = testRow.FindChildElements<ILabel>(CellLocator);

            if (
                cells[NameIndex].Text.Equals(test.Name)
                && cells[MethodIndex].Text.Equals(test.Method)
                && TestStatusUtility.Normalize(cells[StatusIndex].Text).Equals(test.Status)
                && TimeUtil.TryCompareDates(cells[StartTimeIndex].Text, test.StartTime)
                && TimeUtil.TryCompareDates(cells[EndTimeIndex].Text, test.EndTime)
            )
            {
                return testRow;
            }
        }

        return null;
    }
}