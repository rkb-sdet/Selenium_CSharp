using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
using WebDriverManager.DriverConfigs.Impl;

namespace Selenium_CSharp
{
    internal class FunctionalTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        [SetUp]
        public void StartBrowser()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig()); // Set up the ChromeDriver using WebDriverManager
            driver = new ChromeDriver(); // Initialize the ChromeDriver
            driver.Manage().Window.Maximize(); // Maximize the browser window
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5); // Set implicit wait time
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Create an explicit wait instance
            driver.Navigate().GoToUrl("https://rahulshettyacademy.com/loginpagePractise/"); // landing url 
        }


        [Test]
        public void VerifyLogin()
        {
            driver.FindElement(By.Id("username")).SendKeys("rahulshettyacademy");
            driver.FindElement(By.Id("password")).SendKeys("Learning@830$3mK2");

            // radio button
            IList<IWebElement> radioBtns = driver.FindElements(By.CssSelector("input[type='radio']"));
            foreach (IWebElement rdo in radioBtns) 
            {
                if (rdo.GetAttribute("value").Equals("user"))
                { 
                    rdo.Click();
                }
            }


            // dropdown
            IWebElement dropdown = driver.FindElement(By.CssSelector("select.form-control"));
            SelectElement select = new SelectElement(dropdown);
            select.SelectByText("Teacher");

            // wait for popup button
            IWebElement okBtn = wait.Until(drv =>
            {
                IWebElement ele = drv.FindElement(By.Id("okayBtn"));
                return ele.Displayed ? ele : null;
            });

            // click popup ok button
            okBtn.Click();

            // wait until modal disappears
            wait.Until(drv =>
            {
                try
                {
                    return !drv.FindElement(By.Id("myModal")).Displayed;
                }
                catch
                {
                    return true;
                }
            });

            // now click checkbox
            driver.FindElement(By.Id("terms")).Click();

            driver.FindElement(By.XPath("//input[@value='Sign In']")).Click();
            string errorMessage = driver.FindElement(By.CssSelector("div.alert-danger")).Text;
            TestContext.Progress.WriteLine($"Error message: {errorMessage}");
            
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
