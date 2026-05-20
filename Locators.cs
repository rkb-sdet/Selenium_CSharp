using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using WebDriverManager.DriverConfigs.Impl;
using OpenQA.Selenium.Support.UI;

namespace Selenium_CSharp
{
    internal class Locators
    {

        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void StartBrowser()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig()); // Set up the ChromeDriver using WebDriverManager
            driver = new ChromeDriver(); // Initialize the ChromeDriver
            //driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5); // Set implicit wait time
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Create an explicit wait instance

            driver.Manage().Window.Maximize(); // Maximize the browser window
            driver.Navigate().GoToUrl("https://rahulshettyacademy.com/loginpagePractise/");
        }

        [Test]
        public void Test1()
        {
            // username - ID
            driver.FindElement(By.Id("username")).SendKeys("rahulshettyacademy");
            driver.FindElement(By.Id("username")).Clear();
            driver.FindElement(By.Id("username")).SendKeys("rohitbhardwaj");

            // password - NAME
            driver.FindElement(By.Name("password")).SendKeys("Learning@830$3mK2");

            // button - CSS Selector
            //driver.FindElement(By.CssSelector("input[value='Sign In']")).Click();
            driver.FindElement(By.XPath("//input[@value='Sign In']")).Click();

            //Thread.Sleep(3000);

            // error message - CSS Selector
            // Use a lambda-based wait instead of SeleniumExtras.ExpectedConditions to avoid assembly reference/version
            // mismatches with the DotNetSeleniumExtras package.
            wait.Until(drv => drv.FindElement(By.XPath("//input[@value='Sign In']")).GetAttribute("value") == "Sign In");
            string errorMessage = driver.FindElement(By.CssSelector("div.alert-danger")).Text;
            TestContext.Progress.WriteLine($"Error message: {errorMessage}");

            // link - Link Text
            //driver.FindElement(By.LinkText("Free Access to InterviewQues/ResumeAssistance/Material")).Click() ;
            IWebElement link = driver.FindElement(By.LinkText("Free Access to InterviewQues/ResumeAssistance/Material"));

            // Validate url of the link text
            string hrefAttr = link.GetAttribute("href");
            string expectedUrl = "https://rahulshettyacademy.com/documents-request";
            Assert.That(hrefAttr, Is.EqualTo(expectedUrl), $"Expected URL: {expectedUrl}, but got: {hrefAttr}");

            // Click on the checkbox using XPath
            driver.FindElement(By.XPath("//div[@class='form-group'][5]/label/span/input")).Click();
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Dispose(); // Dispose the driver to release resources
            driver = null; // Set driver to null to avoid potential issues with accessing it after disposal
        }
    }
}
