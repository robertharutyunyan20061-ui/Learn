using Soft.BaseClass;
using Soft.Pages;
using NUnit.Framework;
using Soft.Configs;

namespace Soft.Tests;

public class LoginTest : DriverSetUp
{
    public LoginTest()
    {
        TestUrl = Config.Url;
    }

    [Test]
    public void Login()
    {
        LoginPage.Login();
        Assert.IsTrue(BasePage.FindElement(Locators.ABalance).Displayed, "Login Failed");
    }

    [Test]
    public void CasinoProvidersSelect()
    {
        LoginPage.Login();
        LoginPage.CasinoProviders();
        LoginPage.TopProviders(Locators.Providers);
        Assert.IsTrue(BasePage.FindElement(Locators.AProviders).Displayed, "Failed to select the providers");

    }
    [Test]
    public void SelectRandomGame()
    {
        LoginPage.Login();
        LoginPage.CasinoProviders();
        LoginPage.TopProviders(Locators.Providers);
        LoginPage.ChooseRandomGame(Locators.CasinoGames);
        Assert.IsTrue(_driver.Url.Contains("openGames"), "Failed to open the game");
    }

}