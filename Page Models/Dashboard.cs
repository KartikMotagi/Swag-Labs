using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V85.CSS;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;
using Swag_Labs.Configuration_Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Page_Models
{
    public class Dashboard
    {
        public IWebDriver driver;

        public IJavaScriptExecutor js;
        public Dashboard(IWebDriver _driver)
        {
            this.driver = _driver;
            this.js = (IJavaScriptExecutor)driver;
            PageFactory.InitElements(driver, this);
        }

        [FindsBy(How = How.XPath, Using = "//div[text()='Sauce Labs Backpack']")] IWebElement Select_Item_Bag;

        [FindsBy(How = How.Id, Using = "back-to-products")] IWebElement Back_To_Products;

        [FindsBy(How = How.XPath, Using = "//select[@class='product_sort_container']")] IWebElement Filter_Select;

        [FindsBy(How = How.Id, Using = "add-to-cart-sauce-labs-backpack")] IWebElement Add_To_Cart;

        [FindsBy(How = How.Id, Using = "shopping_cart_container")] IWebElement Cart_Select;

        public void Dashboard_Info()
        {
            // Scroll down 500 pixels
            js.ExecuteScript("window.scrollBy(0,500);");
            Thread.Sleep(2000);

            //Scroll to Top of the Page
            js.ExecuteScript("window.scrollTo(0, 0);");
            Thread.Sleep(2000);

            Select_Item_Bag.Click();
            Thread.Sleep(2000);

            Back_To_Products.Click();
            Thread.Sleep(2000);

            SelectElement select = new SelectElement(Filter_Select);
            select.SelectByValue("hilo");
            Thread.Sleep(2000);

            select.SelectByValue("az");
            Thread.Sleep(2000);

            Add_To_Cart.Click();
            Thread.Sleep(2000);

            Cart_Select.Click();
            Thread.Sleep(2000);
        }

    }
}
