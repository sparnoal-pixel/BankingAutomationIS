using BankingAutomationIS.Pages;
using BankingAutomationIS.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;

namespace BankingAutomationIS.Tests
{
    [NUnit.Framework.TestFixture]
    public class CreateAndDeleteCustomerTests
    {
        private IWebDriver _driver = null!;
        private LoginPage loginPage = null!;
        private BankManagerPage bankManagerPage = null!;
        private WebDriverWait wait = null!;

        [NUnit.Framework.SetUp]
        public void Setup()
        {
            _driver = WebDriverManager.StartDriver();
            _driver.Manage().Window.Maximize();
            _driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");

            loginPage = new LoginPage(_driver);
            bankManagerPage = new BankManagerPage(_driver);
            wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        // ---------- Test Case 1: Add Customers and Verify Presence ----------
        [NUnit.Framework.Test]
        public void AddCustomersAndVerifyPresence()
        {
            // Login as Bank Manager
            loginPage.LoginAsBankManager();

            // Go to Add Customer tab
            bankManagerPage.GoToAddCustomerTab();

            // Read CSV data
            string csvPath = Path.Combine("TestData", "customers.csv");
            List<Dictionary<string, string>> customers = RobustCsvReader.ReadCsv(csvPath);

            // Add customers
            foreach (var customer in customers)
            {
                bankManagerPage.AddCustomer(customer["FirstName"], customer["LastName"], customer["Postcode"]);

                // Handle alert after adding
                try
                {
                    wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());
                    _driver.SwitchTo().Alert().Accept();
                }
                catch (WebDriverTimeoutException) { }
            }

            // Go to Customers tab
            bankManagerPage.GoToCustomersTab();

            // Verify all customers exist
            foreach (var customer in customers)
            {
                NUnit.Framework.Assert.That(
                    IsCustomerPresent(customer["FirstName"], customer["LastName"]),
                    NUnit.Framework.Is.True,
                    $"Customer {customer["FirstName"]} {customer["LastName"]} not found in table"
                );
            }
        }

        // ---------- Test Case 2: Delete Specific Customers and Verify Deletion ----------
        [NUnit.Framework.Test]
        public void DeleteSpecificCustomersAndVerify()
        {
            // Login as Bank Manager
            loginPage.LoginAsBankManager();

            // Go to Customers tab
            bankManagerPage.GoToCustomersTab();

            // Delete specific customers
            bankManagerPage.DeleteCustomer("Jackson", "Frank");
            bankManagerPage.DeleteCustomer("Christopher", "Connely");

            // Verify deletion
            NUnit.Framework.Assert.That(
                !IsCustomerPresent("Jackson", "Frank"),
                NUnit.Framework.Is.True,
                "Customer Jackson Frank still present after deletion"
            );
            NUnit.Framework.Assert.That(
                !IsCustomerPresent("Christopher", "Connely"),
                NUnit.Framework.Is.True,
                "Customer Christopher Connely still present after deletion"
            );
        }

        // Helper method to check if a customer exists in the table
        private bool IsCustomerPresent(string firstName, string lastName)
        {
            try
            {
                return wait.Until(d =>
                {
                    var rows = d.FindElements(By.XPath("//table[@class='table table-bordered table-striped']/tbody/tr"));
                    foreach (var row in rows)
                    {
                        var cells = row.FindElements(By.TagName("td"));
                        if (cells.Count >= 3)
                        {
                            if (cells[0].Text.Trim() == firstName && cells[1].Text.Trim() == lastName)
                                return true;
                        }
                    }
                    return false;
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        [NUnit.Framework.TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }
    }
}
