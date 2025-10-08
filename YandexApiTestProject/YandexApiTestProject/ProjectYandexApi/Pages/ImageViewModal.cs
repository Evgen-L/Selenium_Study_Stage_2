using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class ImageViewModal : Form
{
    private const string ImageLocator = "//img[@class='scalable-preview__image']";
    
    private readonly IButton closeButton = ElementFactory.GetButton(By.XPath("//button[contains(@class, 'slider__button_close')]"), "Close");

    public ImageViewModal() : base(
        locator: By.XPath(ImageLocator),
        name: "Image View Modal"
    ) { }

    public void Close()
    {
        closeButton.Click();
    }
}