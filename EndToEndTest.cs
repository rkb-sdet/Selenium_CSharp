using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using WebDriverManager.DriverConfigs.Impl;

namespace Selenium_CSharp
{
    internal class EndToEndTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        private string expectedProduct = "Nokia Edge";

        private string successPurchase =
            "Thank you! Your order will be delivered in next few weeks :-).";

        [SetUp]
        public void StartBrowser()
        {
            // Setup Chrome Driver
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());

            // Chrome Options
            ChromeOptions options = new ChromeOptions();

            // Disable password manager popup
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);

            // Disable notifications
            options.AddArgument("--disable-notifications");

            // Disable password breach popup
            options.AddArgument("--disable-save-password-bubble");
            options.AddArgument("--disable-features=PasswordCheck");
            options.AddArgument("--disable-features=AutofillServerCommunication");

            // Disable popup blocking
            options.AddArgument("--disable-popup-blocking");

            // Open browser in guest mode
            options.AddArgument("--guest");

            // Start browser with options
            driver = new ChromeDriver(options);

            // Browser settings
            driver.Manage().Window.Maximize();

            driver.Manage().Timeouts().ImplicitWait =
                TimeSpan.FromSeconds(5);

            // Explicit Wait
            wait = new WebDriverWait(driver,
                TimeSpan.FromSeconds(10));

            // Launch URL
            driver.Navigate().GoToUrl(
                "https://rahulshettyacademy.com/loginpagePractise/");
        }

        [Test]
        public void EndToEndFlow()
        {
            // Login
            driver.FindElement(By.Id("username"))
                .SendKeys("rahulshettyacademy");

            driver.FindElement(By.Id("password"))
                .SendKeys("Learning@830$3mK2");

            // Radio button selection
            IList<IWebElement> radioBtns =
                driver.FindElements(By.CssSelector("input[type='radio']"));

            foreach (IWebElement rdo in radioBtns)
            {
                if (rdo.GetAttribute("value").Equals("user"))
                {
                    rdo.Click();
                }
            }

            // Dropdown selection
            IWebElement dropdown =
                driver.FindElement(By.CssSelector("select.form-control"));

            SelectElement select =
                new SelectElement(dropdown);

            select.SelectByText("Teacher");

            // Wait for popup OK button
            IWebElement okBtn = wait.Until(drv =>
            {
                IWebElement ele =
                    drv.FindElement(By.Id("okayBtn"));

                return ele.Displayed ? ele : null;
            });

            // Click OK button
            okBtn.Click();

            // Wait until modal disappears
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

            // Click Terms checkbox
            driver.FindElement(By.Id("terms")).Click();

            // Sign In
            driver.FindElement(By.XPath("//input[@value='Sign In']"))
                .Click();

            // Wait until redirected to shop page
            wait.Until(driverr => driverr.Url.Contains("shop"));

            // Get all product cards
            IList<IWebElement> cards =
                driver.FindElements(By.ClassName("card"));

            // Find expected product and add to cart
            foreach (IWebElement card in cards)
            {
                string title =
                    card.FindElement(By.CssSelector(".card-title a")).Text;

                if (title.Equals(expectedProduct))
                {
                    card.FindElement(
                        By.XPath("(//button[contains(text(),'Add')])[1]"))
                        .Click();
                }
            }

            // Checkout page
            driver.FindElement(
                By.XPath("//a[contains(.,'Checkout')]"))
                .Click();

            // Verify price
            Assert.That(
                driver.FindElement(
                    By.XPath("//tbody/tr/td[4]/strong[1]")).Text
                .Equals(
                    driver.FindElement(
                        By.CssSelector("td[class='text-right'] h3 strong")).Text),
                "Incorrect Price"
            );

            // Proceed checkout
            driver.FindElement(
                By.XPath("//button[normalize-space()='Checkout']"))
                .Click();

            // Enter country
            driver.FindElement(By.Id("country"))
                .SendKeys("India");

            // Wait for India suggestion
            wait.Until(drv =>
            {
                try
                {
                    return drv.FindElement(By.LinkText("India")).Displayed;
                }
                catch
                {
                    return false;
                }
            });

            // Select India
            driver.FindElement(
                By.XPath("//a[normalize-space()='India']"))
                .Click();

            // Terms checkbox
            driver.FindElement(
                By.CssSelector("label[for='checkbox2']"))
                .Click();

            // Purchase
            driver.FindElement(
                By.CssSelector("input[value='Purchase']"))
                .Click();

            // Verify success message
            string actualMessage = driver.FindElement(
                By.CssSelector(".alert.alert-success.alert-dismissible"))
                .Text
                .Trim();

            Assert.That(
                actualMessage.Contains(successPurchase),
                "Purchase success message not matched!"
            );

            TestContext.Progress.WriteLine(
                "Congratulations! " +
                expectedProduct +
                " successfully purchased");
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
                    TestContext.Progress.WriteLine(
                        $"Exception while quitting driver: {ex}");
                }
                finally
                {
                    try
                    {
                        driver.Dispose();
                    }
                    catch
                    {
                        // Ignore dispose exception
                    }

                    driver = null;
                }
            }
        }
    }
}