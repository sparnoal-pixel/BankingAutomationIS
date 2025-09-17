using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace BankingAutomationIS.Pages
{
    public class LoginPage
    {
        private IWebDriver _driver;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Bank Manager login
        public void LoginAsBankManager()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            IWebElement managerBtn = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Bank Manager Login']"))
            );
            managerBtn.Click();
        }

        // Customer login
        public void LoginAsCustomer()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            IWebElement customerBtn = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Customer Login']"))
            );
            customerBtn.Click();
        }
    }
}
