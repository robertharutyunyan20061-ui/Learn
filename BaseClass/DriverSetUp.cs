using Soft.Configs;
using Soft.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;

namespace Soft.BaseClass;

public class DriverSetUp
{
    public IWebDriver _driver;
    public Actions _actions;
    public string TestUrl;

    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        _actions = new Actions(_driver);
        _driver.Navigate().GoToUrl(TestUrl);
        BasePage.InitDriver(_driver , _actions);

    }

    [TearDown]
    public void TearDown()  
    {
        _driver.Quit();
        _driver.Dispose();
    }
}