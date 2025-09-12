using Soft.BaseClass;
using Soft.Configs;
using Soft.Pages;


namespace Soft.Tests
{
    public class ChangeLanguageTest : DriverSetUp
    {
        public ChangeLanguageTest()
        {
            TestUrl = Config.Url_hy;
        }

        [Test]
        public void Test()
        {
            LoginPage.ChangeLanguage();
            Assert.AreEqual("https://www.vbet.am/en/" , _driver.Url , "The language has not changed to English");
        }
    }
}
