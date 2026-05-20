using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;
using WebDriverManager.DriverConfigs.Impl;
using NUnit.Framework;

namespace Selenium_CSharp
{
    internal class SeleniumFirst
    {
        private IWebDriver driver;

        [SetUp]
        public void  StartBrowser()
        {
            // Set up the ChromeDriver using WebDriverManager
            // This will automatically download the appropriate version of ChromeDriver and set it up for use
            // Note: Ensure that you have the WebDriverManager package installed in your project to use this functionality
            // You can install WebDriverManager via NuGet Package Manager with the command: Install-Package WebDriverManager
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig()); // Set up the ChromeDriver using WebDriverManager
            driver = new ChromeDriver(); // Initialize the ChromeDriver
            TestContext.Progress.WriteLine("Starting the browser...");
        }

        [Test]
        public void Test1()
        {
            TestContext.Progress.WriteLine("This is Test 1");
            driver.Navigate().GoToUrl("https://rahulshettyacademy.com/loginpagePractise/"); // Navigate to the specified URL
            TestContext.Progress.WriteLine(driver.Title); // Write the title of the page to the test output
            TestContext.Progress.WriteLine(driver.Url); // Write the current URL of the page to the test output

        }



        [TearDown]
        public void CloseBrowser()
        {
            if (driver != null)
            {
                try
                {
                    driver.Quit();
                }
                catch (Exception ex)
                {
                    TestContext.Progress.WriteLine($"Exception while quitting driver: {ex}");
                }
                finally
                {
                    try { driver.Dispose(); } catch { /* swallow dispose exceptions */ }
                    driver = null;
                }
            }
        }
    }
}
