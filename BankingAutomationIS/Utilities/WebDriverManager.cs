using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BankingAutomationIS.Utilities
{
    public static class WebDriverManager
    {
        public static IWebDriver StartDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            return new ChromeDriver(options);
        }
    }
}
