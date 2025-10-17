using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using UnionReportingWebTestProject.Core.Utils;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class TestsTableForm : Form
{
    private readonly By CellLocator = By.XPath("/td");
    private readonly By ShowButtonLocator = By.XPath("//a[text()='Show']");

    private readonly IList<ILabel> findTestElements =
        ElementFactory.FindElements<ILabel>(By.XPath("//table[@id='allTests']//tr[td]"), "Tests");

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
        FindTestRow(test)
            ?.FindChildElement<IButton>(ShowButtonLocator)
            .Click();
    }

    public bool IsTestPresent(TestResponse test)
    {
        return FindTestRow(test) != null;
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

    private ILabel FindTestRow(TestResponse test)
    {
        foreach (var testRow in findTestElements)
        {
            var cells = testRow.FindChildElements<ILabel>(CellLocator);

            if (
                cells[NameIndex].Text.Equals(test.Name)
                && cells[MethodIndex].Text.Equals(test.Method)
                && TestStatusUtility.Normalize(cells[StatusIndex].Text).Equals(test.Status)
                && cells[StartTimeIndex].Text.Equals(test.StartTime)
                && cells[EndTimeIndex].Text.Equals(test.EndTime)
                && cells[DurationIndex].Text.Equals(test.Duration)
            )
            {
                return testRow;
            }
        }

        return null;
    }
}