using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Configuration_Files
{
    [TestFixture]
    public class Config
    {
        public static IWebDriver _driver;

        [OneTimeSetUp]
        public void Setup()
        {
            // Create Chrome options
            ChromeOptions options = new ChromeOptions();

            // Disable password manager & breach detection
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            // Optional: Disable save password popup completely
            options.AddArgument("--disable-save-password-bubble");

            // Optional: Run in incognito (clean session every time)
            options.AddArgument("--incognito");

            // Create ChromeDriver instance with options
            _driver = new ChromeDriver(options);

            // Maximize the browser window
            _driver.Manage().Window.Maximize();

            // Navigate to the URL
            _driver.Url = "https://www.saucedemo.com/";

            // Set implicit wait
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _driver.Close();
        }
    }
}
