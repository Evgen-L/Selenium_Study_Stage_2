using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class ProjectDetailsForm : Form
{
    public TestsTableForm TestsTableForm => new();

    public ProjectDetailsForm() : base
    (
        locator: By.XPath("//button[@data-target='#addTest']"),
        name: "Project Profile Form"
    ) { }
}