using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class DeleteModalForm : Form
{
    private const string SubmitDeleteButtonLocator = "//button[contains(@class, 'button_submit')]";
    private readonly IButton submitDeleteButton = ElementFactory.GetButton(By.XPath(SubmitDeleteButtonLocator), "Delete");

    public DeleteModalForm() : base(
        locator: By.XPath(SubmitDeleteButtonLocator),
        name: "Delete File Modal"
    ) { }

    public void SubmitDelete()
    {
        submitDeleteButton.Click();
    }
}