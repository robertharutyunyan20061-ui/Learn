using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Soft.Configs;
using System;

namespace Soft.Pages;

public class BasePage
{
    public static  IWebDriver _driver;
    public static WebDriverWait _wait;
    public static Actions _actions;


    public static void InitDriver(IWebDriver driver, Actions actions)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        _actions = actions;

    }

    public static IWebElement FindElement(By locator)
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }
  

    public static void MoveToElement(IWebElement locator)
    {
        _actions.MoveToElement(locator).Perform();
    }

    public static void FindElements(By locator)
    {
         _driver.FindElements(locator);
    }



}