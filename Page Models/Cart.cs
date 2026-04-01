using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V131.DOM;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenQA.Selenium.BiDi.Modules.Script.RealmInfo;

namespace Swag_Labs.Page_Models
{
    public class Cart
    {
        public IWebDriver driver;
        public Cart(IWebDriver _driver)
        {
            this.driver = _driver;
            PageFactory.InitElements(driver, this);

        }

        [FindsBy(How = How.Id, Using = "checkout")] IWebElement Checkout_Select;

        [FindsBy(How = How.Id, Using = "first-name")] IWebElement FirstName;

        [FindsBy(How = How.Id, Using = "last-name")] IWebElement LastName;

        [FindsBy(How = How.Id, Using = "postal-code")] IWebElement ZipCode;

        [FindsBy(How = How.Id, Using = "continue")] IWebElement Continue;

        [FindsBy(How = How.Id, Using = "finish")] IWebElement Finish;

        [FindsBy(How = How.XPath, Using = "//h2[text() = 'Thank you for your order!']")] IWebElement Completion_Order_Text;

        [FindsBy(How = How.Id, Using = "back-to-products")] IWebElement BackToProducts;

        [FindsBy(How = How.Id, Using = "react-burger-menu-btn")] IWebElement Menu_Button;

        [FindsBy(How = How.Id, Using = "logout_sidebar_link")] IWebElement Logout;

        public void Cart_Info(string fname, string lname, string zip)
        {
            Checkout_Select.Click();
            Thread.Sleep(2000);

            FirstName.SendKeys(fname);
            Thread.Sleep(2000);

            LastName.SendKeys(lname);
            Thread.Sleep(2000);

            ZipCode.SendKeys(zip);
            Thread.Sleep(2000);

            Continue.Click();
            Thread.Sleep(2000);

            Finish.Click();
            Thread.Sleep(2000);

            string text = Completion_Order_Text.Text;
            Console.WriteLine(text);

            BackToProducts.Click();
            Thread.Sleep(2000);

            Menu_Button.Click();
            Thread.Sleep(2000);

            Logout.Click();
            Thread.Sleep(2000);
        }
    }
}
