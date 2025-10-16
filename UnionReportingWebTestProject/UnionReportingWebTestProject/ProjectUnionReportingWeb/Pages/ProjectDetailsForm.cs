using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

/// <summary>
/// Вопрос нужен ли этот класс? Он скорее для логирования, мол, страница профиля проекта открылась, основная логика в классе с таблицами
/// </summary>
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