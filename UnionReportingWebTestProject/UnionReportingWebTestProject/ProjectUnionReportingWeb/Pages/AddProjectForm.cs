using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace UnionReportingWebTestProject.ProjectUnionReportingWeb.Pages;

public class AddProjectForm : Form
{
    private ITextBox NewProjectNameField => ElementFactory.GetTextBox(By.XPath("//input[@id='projectName']"), "Enter Project Name");
    private IButton SaveProjectButton => ElementFactory.GetButton(By.XPath("//button[@class='btn btn-primary']"), "Save Project");
    private ILabel SuccessAlert => ElementFactory.GetLabel(By.XPath("//*[@class='alert alert-success']"), "Project Saved Alert");
    private ILabel ErrorAlert => ElementFactory.GetLabel(By.XPath("//*[@class='alert alert-danger']"), "Error Save Project Alert");

    public AddProjectForm() : base
    (
        locator: By.XPath("//*[@id='addProjectForm']"),
        name: "Add Project Form"
    ) { }

    public void EnterProjectName(string projectName)
    {
        NewProjectNameField.ClearAndType(projectName);
    }

    public void ClickSaveProjectButton()
    {
        SaveProjectButton.Click();
    }

    public bool WaitForSuccessAlertPresent()
    {
        return SuccessAlert.State.WaitForDisplayed();
    }
    
    public bool WaitForErrorAlertPresent()
    {
        return ErrorAlert.State.WaitForDisplayed();
    }
}