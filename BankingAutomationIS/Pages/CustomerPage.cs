using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace BankingAutomationIS.Pages
{
    public class CustomerPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CustomerPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20)); // AngularJS safe wait
        }

        public CustomerPage SelectCustomer(string customerName)
        {
            var dropdown = _wait.Until(d => d.FindElement(By.Id("userSelect")));
            var select = new SelectElement(dropdown);

            // Wait until options are rendered
            _wait.Until(d => select.Options.Count > 1);

            var optionToSelect = select.Options.FirstOrDefault(o => o.Text.Trim() == customerName.Trim());
            if (optionToSelect == null)
            {
                throw new NoSuchElementException(
                    $"Customer '{customerName}' not found. Available: {string.Join(", ", select.Options.Select(o => o.Text))}"
                );
            }

            optionToSelect.Click();
            return this;
        }

        public CustomerPage ClickLogin()
        {
            var loginButton = _wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(
                By.CssSelector("button[type='submit']")));
            loginButton.Click();
            return this;
        }

        public CustomerPage SelectAccount(string accountNumber)
        {
            var dropdown = _wait.Until(d => d.FindElement(By.Id("accountSelect")));
            var select = new SelectElement(dropdown);

            _wait.Until(d => select.Options.Count > 0);

            var optionToSelect = select.Options.FirstOrDefault(o => o.Text.Trim() == accountNumber.Trim());
            if (optionToSelect == null)
            {
                throw new NoSuchElementException(
                    $"Account '{accountNumber}' not found. Available: {string.Join(", ", select.Options.Select(o => o.Text))}"
                );
            }

            optionToSelect.Click();
            return this;
        }

        public CustomerPage DepositAmount(string amount)
        {
            _driver.FindElement(By.CssSelector("button[ng-click='deposit()']")).Click();
            var input = _wait.Until(d => d.FindElement(By.CssSelector("input[ng-model='amount']")));
            input.Clear();
            input.SendKeys(amount);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            return this;
        }

        public CustomerPage WithdrawAmount(string amount)
        {
            _driver.FindElement(By.CssSelector("button[ng-click='withdrawl()']")).Click();
            var input = _wait.Until(d => d.FindElement(By.CssSelector("input[ng-model='amount']")));
            input.Clear();
            input.SendKeys(amount);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            return this;
        }

        public CustomerPage PerformTransaction(string type, int amount)
        {
            if (type.Equals("credit", StringComparison.OrdinalIgnoreCase))
                DepositAmount(amount.ToString());
            else if (type.Equals("debit", StringComparison.OrdinalIgnoreCase))
                WithdrawAmount(amount.ToString());
            else
                throw new ArgumentException($"Unknown transaction type: {type}");
            return this;
        }

        public string GetBalance()
        {
            // Use absolute XPath to locate the balance element
            var balanceElement = _wait.Until(d =>
            {
                try
                {
                    var el = d.FindElement(By.XPath("/html/body/div/div/div[2]/div/div[2]/strong[2]"));
                    if (el.Displayed && int.TryParse(el.Text.Trim(), out _))
                        return el;
                }
                catch (NoSuchElementException)
                {
                    // Element not yet present, continue waiting
                }
                return null;
            });

            if (balanceElement == null)
                throw new NoSuchElementException("Could not find the balance element on the Customer page.");

            return balanceElement.Text.Trim();
        }

        public CustomerTransactionsPage GoToTransactionsTab()
        {
            var transactionsButton = _wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(
                By.CssSelector("button[ng-click='transactions()']")));
            transactionsButton.Click();
            return new CustomerTransactionsPage(_driver);
        }
    }
}

