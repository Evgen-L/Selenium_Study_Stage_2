using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class AddProjectForm : Form
{
    private readonly ITextBox newProjectNameField = ElementFactory.GetTextBox(By.XPath("//input[@id='projectName']"), "Enter Project Name");
    private readonly IButton saveProjectButton = ElementFactory.GetButton(By.XPath("//button[@class='btn btn-primary']"), "Save Project");
    private readonly ILabel successAlert = ElementFactory.GetLabel(By.XPath("//*[@class='alert alert-success']"), "Project Saved Alert");
    private readonly ILabel errorAlert = ElementFactory.GetLabel(By.XPath("//*[@class='alert alert-danger']"), "Error Save Project Alert");

    public AddProjectForm() : base
    (
        locator: By.XPath("//*[@id='addProjectForm']"),
        name: "Add Project Form"
    ) { }

    public void EnterProjectName(string projectName)
    {
        newProjectNameField.ClearAndType(projectName);
    }

    public void ClickSaveProjectButton()
    {
        saveProjectButton.Click();
    }

    public bool WaitForSuccessAlertPresent()
    {
        return successAlert.State.WaitForDisplayed();
    }
    
    public bool WaitForErrorAlertPresent()
    {
        return errorAlert.State.WaitForDisplayed();
    }
}