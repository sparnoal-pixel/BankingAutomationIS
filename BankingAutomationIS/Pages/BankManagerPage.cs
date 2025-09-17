using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace BankingAutomationIS.Pages
{
    public class BankManagerPage
    {
        private IWebDriver _driver;

        public BankManagerPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Navigate to Add Customer Tab
        public void GoToAddCustomerTab()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            IWebElement addCustBtn = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Add Customer')]"))
            );

            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", addCustBtn);
            addCustBtn.Click();
        }

        // Navigate to Customers Tab
        public void GoToCustomersTab()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            IWebElement customersBtn = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Customers')]"))
            );

            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", customersBtn);
            customersBtn.Click();
        }

        // Add a customer
        public void AddCustomer(string firstName, string lastName, string postCode)
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            IWebElement fName = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[ng-model='fName']")));
            fName.Clear();
            fName.SendKeys(firstName);

            IWebElement lName = _driver.FindElement(By.CssSelector("input[ng-model='lName']"));
            lName.Clear();
            lName.SendKeys(lastName);

            IWebElement pCode = _driver.FindElement(By.CssSelector("input[ng-model='postCd']"));
            pCode.Clear();
            pCode.SendKeys(postCode);

            IWebElement addBtn = _driver.FindElement(By.CssSelector("button[type='submit']"));
            addBtn.Click();

            // Handle alert
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            alert.Accept();
        }

        // Delete a customer
        public void DeleteCustomer(string firstName, string lastName)
        {
            GoToCustomersTab();
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            var rows = wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")));
            foreach (var row in rows)
            {
                if (row.Text.Contains(firstName) && row.Text.Contains(lastName))
                {
                    var deleteBtn = row.FindElement(By.CssSelector("button"));
                    deleteBtn.Click();
                    break;
                }
            }
        }
    }
}
