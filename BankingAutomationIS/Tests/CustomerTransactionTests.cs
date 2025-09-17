using NUnit.Framework;
using OpenQA.Selenium;
using BankingAutomationIS.Pages;
using BankingAutomationIS.Utilities;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BankingAutomationIS.Tests
{
    [TestFixture]
    public class CustomerTransactionTests
    {
        private IWebDriver _driver = null!;
        private LoginPage loginPage = null!;
        private CustomerPage customerPage = null!;

        [SetUp]
        public void Setup()
        {
            _driver = WebDriverManager.StartDriver();
            _driver.Manage().Window.Maximize();
            _driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
            loginPage = new LoginPage(_driver);
            customerPage = new CustomerPage(_driver);
        }

        [Test]
        public void PerformTransactionsAndVerifyBalance()
        {
            loginPage.LoginAsCustomer();

            customerPage.SelectCustomer("Hermoine Granger")
                        .ClickLogin()
                        .SelectAccount("1003");

            var transactions = RobustCsvReader.ReadCsv(Path.Combine("TestData", "transactions.csv"));

            foreach (var txn in transactions)
            {
                string type = GetValue(txn, "TransactionType", "Type");
                int amount = int.Parse(GetValue(txn, "Amount"));

                // 1️⃣ Fetch current balance from UI
                string balanceText = customerPage.GetBalance();
                if (!int.TryParse(balanceText, out int currentBalance))
                    Assert.Fail($"Unable to parse current balance from UI: {balanceText}");

                // 2️⃣ Perform transaction
                customerPage.PerformTransaction(type, amount);

                // 3️⃣ Calculate expected balance based on transaction type
                int expectedBalance = currentBalance;
                if (type.Equals("credit", System.StringComparison.OrdinalIgnoreCase))
                    expectedBalance += amount;
                else if (type.Equals("debit", System.StringComparison.OrdinalIgnoreCase))
                    expectedBalance -= amount;
                else
                    Assert.Fail($"Unknown transaction type: {type}");

                // 4️⃣ Verify updated balance (with retry for AngularJS update)
                bool balanceVerified = false;
                for (int retry = 0; retry < 5; retry++)
                {
                    string newBalanceText = customerPage.GetBalance();
                    if (int.TryParse(newBalanceText, out int actualBalance))
                    {
                        Assert.That(actualBalance, Is.EqualTo(expectedBalance),
                            $"Balance mismatch after {type} of {amount}");
                        TestContext.WriteLine($"Transaction {type} {amount}: Balance = {actualBalance}");
                        balanceVerified = true;
                        break;
                    }
                    Thread.Sleep(500); // small wait for UI update
                }

                if (!balanceVerified)
                    Assert.Fail($"Balance verification failed after {type} of {amount}");
            }

            // 5️⃣ Verify transactions tab
            var transactionsPage = customerPage.GoToTransactionsTab();
            var allTransactions = transactionsPage.GetAllTransactions();
            Assert.That(allTransactions, Is.Not.Empty, "No transactions found in Transactions tab");

            string? lastTransaction = transactionsPage.GetLastTransaction();
            TestContext.WriteLine($"Last transaction: {lastTransaction ?? "None"}");
        }

        private string GetValue(Dictionary<string, string> row, params string[] possibleKeys)
        {
            foreach (var key in possibleKeys)
            {
                if (!string.IsNullOrWhiteSpace(key))
                {
                    if (row.ContainsKey(key)) return row[key];
                    foreach (var k in row.Keys)
                    {
                        if (string.Equals(k.Trim(), key.Trim(), System.StringComparison.OrdinalIgnoreCase))
                            return row[k];
                    }
                }
            }
            throw new KeyNotFoundException(
                $"None of the keys [{string.Join(",", possibleKeys)}] found in CSV row. " +
                $"Available keys: {string.Join(",", row.Keys)}"
            );
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }
    }
}
