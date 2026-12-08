using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UAT_10th_Class.PomTests.PageObjects.SauceDemo;

// ==========================================
// PAGE OBJECT 3: SHOPPING CART PAGE
// ==========================================
public class CartPage
{
    public IWebDriver WebDriver { get; }

    public HeaderComponent Header { get; }

    private IWebElement PageTitle => WebDriver.FindElement(By.ClassName("title"));
    private IReadOnlyCollection<IWebElement> CartItemNames => WebDriver.FindElements(By.ClassName("inventory_item_name"));
    private IWebElement RemoveBackpackButton => WebDriver.FindElement(By.Id("remove-sauce-labs-backpack"));
    private IWebElement ContinueShoppingButton => WebDriver.FindElement(By.Id("continue-shopping"));

    public string PageTitleText => PageTitle.Text;

    public CartPage(IWebDriver webDriver)
    {
        WebDriver = webDriver;
        Header = new HeaderComponent(webDriver);
    }

    public List<string> GetItemNames()
    {
        return CartItemNames.Select(item => item.Text).ToList();
    }

    public bool ContainsItem(string productName)
    {
        return GetItemNames().Contains(productName);
    }

    // Challenge 1 extension: Remove an item from the cart
    public void RemoveBackpack()
    {
        RemoveBackpackButton.Click();
    }

    public void WaitForItemRemoved(string productName, int timeoutSeconds = 5)
    {
        TimeSpan previousImplicitWait = WebDriver.Manage().Timeouts().ImplicitWait;
        WebDriver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;

        try
        {
            WebDriverWait wait = new(WebDriver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(_ => !ContainsItem(productName));
        }
        finally
        {
            WebDriver.Manage().Timeouts().ImplicitWait = previousImplicitWait;
        }
    }

    public ProductsPage ClickContinueShopping()
    {
        ContinueShoppingButton.Click();
        return new ProductsPage(WebDriver);
    }
}

