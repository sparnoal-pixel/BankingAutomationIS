using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingAutomationIS.Pages
{
    public class CustomerTransactionsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CustomerTransactionsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20)); // increased wait
        }

        public List<string> GetAllTransactions()
        {
            // Wait until table has at least one row
            _wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);

            var rows = _driver.FindElements(By.CssSelector("table tbody tr"));
            return rows.Select(r => r.Text).ToList();
        }

        public string? GetLastTransaction()
        {
            _wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);
            var rows = _driver.FindElements(By.CssSelector("table tbody tr"));
            if (rows.Count > 0) return rows[rows.Count - 1].Text;
            return null;
        }

        public CustomerPage BackToCustomerPage()
        {
            var backButton = _wait.Until(d => d.FindElement(By.CssSelector("button[ng-click='back()']")));
            backButton.Click();
            return new CustomerPage(_driver);
        }
    }
}
