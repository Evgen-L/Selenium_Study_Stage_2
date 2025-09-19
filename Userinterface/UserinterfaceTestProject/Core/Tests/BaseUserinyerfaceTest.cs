using Aquality.Selenium.Browsers;

namespace Userinterface.Core.Tests;

public class BaseUserinyerfaceTest
{
    //Реализовать утилит-классы для получения ссылки вместо поля 
    private string url = "https://userinyerface.com/";
    [SetUp]
    public void SetUp()
    {
        AqualityServices.Browser.Maximize();
        AqualityServices.Browser.GoTo(url);
    }

    [TearDown]
    public void TearDown()
    {
        AqualityServices.Browser.Quit();
    }
}