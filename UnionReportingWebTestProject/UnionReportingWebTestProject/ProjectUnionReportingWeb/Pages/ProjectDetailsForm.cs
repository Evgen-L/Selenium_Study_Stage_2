using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class ProjectDetailsForm : Form
{
    private const string AddTestButtonLocator = "//button[@data-target='#addTest']";

    public TestsTableForm TestsTableForm => new();

    public ProjectDetailsForm() : base
    (
        locator: By.XPath(AddTestButtonLocator),
        name: "Project Profile Form"
    ) { }
}