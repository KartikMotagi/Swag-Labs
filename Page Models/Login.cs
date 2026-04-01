using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Page_Models
{
    public class Login
    {
        public IWebDriver driver;

        public WebDriverWait wait;
        public Login(IWebDriver _driver)
        {
            this.driver = _driver;
            PageFactory.InitElements(driver, this);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        }

        [FindsBy(How = How.Id, Using = "user-name")] IWebElement UserName;

        [FindsBy(How = How.Id, Using = "password")] IWebElement Password;

        [FindsBy(How = How.Id, Using = "login-button")] IWebElement LoginBtn;

        public void Login_Info(String username, String password)
        {
            UserName.SendKeys(username);
            Password.SendKeys(password);

            wait.Until(driver => LoginBtn.Displayed && LoginBtn.Enabled);

            LoginBtn.Click();
        }
    }
}
