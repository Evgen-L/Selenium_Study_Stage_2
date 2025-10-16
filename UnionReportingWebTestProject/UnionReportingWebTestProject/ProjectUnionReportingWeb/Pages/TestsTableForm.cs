using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using UnionReportingWebTestProject.ProjectUnionReportingWeb.Models;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class TestsTableForm : Form
{
    private readonly By CellLocator = By.XPath("/td");
    private readonly By ShowButtonLocator = By.XPath("//a[text()='Show']");
    private readonly IList<IElement> tests = ElementFactory.FindElements<IElement>(By.XPath("//table[@id='allTests']//tr[td]"), "Tests");
    
    public TestsTableForm() : base
    (
        locator: By.XPath("//*[@id='allTests']"),
        name: "Tests Table Form"
    ) { }

    public void ClickShowTest(TestResponse test)
    {
        FindTestRowByValues(test.Name, test.Method, test.Status, test.StartTime, test.EndTime, test.Duration)
            .FindChildElement<IButton>(ShowButtonLocator)
            .Click();
    }

    public bool IsTestPresent(TestResponse test)
    {
        return FindTestRowByValues(test.Name, test.Method, test.Status, test.StartTime, test.EndTime, test.Duration) != null;
    }
    
    private IElement FindTestRowByValues(params string[] values)
    {
        foreach (var test in tests)
        {
            var cells = GetTestCells(test);
            var match = true;

            for (var i = 0; i < Math.Min(values.Length, cells.Count); i++)
            {
                if (!cells[i].Text.Equals(values[i], StringComparison.CurrentCultureIgnoreCase))
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                return test;
            }
        }

        return null;
    }
    
    private List<IElement> GetTestCells(IElement test)
    {
        return test.FindChildElements<IElement>(CellLocator).ToList();
    }
}