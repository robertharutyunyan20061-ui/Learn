using OpenQA.Selenium;

namespace Soft.Configs;

public static class Locators
{
    public static By PromotionClose = By.CssSelector("[class='casino-popup-button-block']");
    public static By Language = By.CssSelector("[tabindex='0']");
    public static By English = By.CssSelector("[data-option-value='eng']");

    public static By SignIn = By.CssSelector("[title='Sign in']");
    public static By Username = By.CssSelector("[name='username']");
    public static By Password = By.CssSelector("[name='password']");
    public static By SubmitButton = By.CssSelector("[type='submit']");
    public static By DepositPopup = By.CssSelector("[id='close_popup_button_id']");

    public static By CasinoLabel = By.CssSelector("[aria-label='Casino']");
    public static By Providers = By.CssSelector("[class='providerItemsBtn']");
    public static By CasinoGames = By.CssSelector("[class='casinoGameItemImage']");
    public static By PlayButton = By.CssSelector("[title='Play']");


    public static By ABalance = By.CssSelector("[class='balanceAmount']");
    public static By AProviders = By.CssSelector("[class='casinoCategoryChooserContainer']");





}
