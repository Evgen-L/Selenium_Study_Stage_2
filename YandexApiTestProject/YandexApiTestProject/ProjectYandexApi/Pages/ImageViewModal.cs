using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace YandexApiTestProject.ProjectYandexApi.Pages;

public class ImageViewModal : Form
{
    private const string ImageLocator = "//img[@class='scalable-preview__image']";
    
    private readonly ILabel imageElement = ElementFactory.GetLabel(By.XPath(ImageLocator), "Image");
    private readonly IButton closeButton = ElementFactory.GetButton(By.XPath("//button[contains(@class, 'slider__button_close')]"), "Close");

    public ImageViewModal() : base(
        locator: By.XPath(ImageLocator),
        name: "Image View Modal"
    ) { }

    public string GetImageUrl()
    {
        return imageElement.GetAttribute("src");
    }

    public string GetImageFileName()
    {
        var url = GetImageUrl();
        var filenameParam = "filename=";
        var startIndex = url.IndexOf(filenameParam) + filenameParam.Length;
        var endIndex = url.IndexOf('&', startIndex);
        return url.Substring(startIndex, endIndex - startIndex);
    }

    public void Close()
    {
        closeButton.Click();
    }
}