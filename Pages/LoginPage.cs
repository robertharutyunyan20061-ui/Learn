using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using Soft.Configs;

namespace Soft.Pages
{
    public class LoginPage : BasePage
    {
        
        public static void ChangeLanguage()
        {

            FindElement(Locators.Language).Click();
            FindElement(Locators.English).Click();
            _wait.Until(driver => driver.Url.Contains("/en/"));
        }
        public static void Login()
        {
            FindElement(Locators.SignIn).Click();
            FindElement(Locators.Username).SendKeys(Config.Username);
            FindElement(Locators.Password).SendKeys(Config.Password);
            FindElement(Locators.SubmitButton).Click();

        }
        public static void CasinoProviders()
        {
            FindElement(Locators.CasinoLabel).Click();
            MoveToElement(FindElement(Locators.Providers));
        }
        public static void TopProviders(By locator)
        {
            IReadOnlyCollection<IWebElement> providerItems = _driver.FindElements(locator);
            List<IWebElement> top10Providers = providerItems.Take(10).ToList();
            foreach (IWebElement provider in top10Providers)
            {
                provider.Click();
            }
        }

        public static void ChooseRandomGame(By locator)
        {
            Random random = new Random();
            int randomIndex = random.Next(0, 20);
            var game = _driver.FindElements(locator).ElementAt(randomIndex);
            _actions.MoveToElement(game).Perform();
            _driver.FindElement(Locators.PlayButton).Click();
            _wait.Until(driver => driver.Url.Contains("openGames"));

        }
    }
}
