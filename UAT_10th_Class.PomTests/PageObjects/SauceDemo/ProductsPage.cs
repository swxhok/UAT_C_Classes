using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UAT_10th_Class.PomTests.PageObjects.SauceDemo;

// ==========================================
// PAGE OBJECT 2: PRODUCTS (INVENTORY) PAGE
// ==========================================
public class ProductsPage
{
    public IWebDriver WebDriver { get; }

    // Sub-Page Object representing the top header / cart bar (composition, just like Lesson 10's AboutYou example!)
    public HeaderComponent Header { get; }

    private IWebElement PageTitle => WebDriver.FindElement(By.ClassName("title"));
    private IWebElement AddBackpackButton => WebDriver.FindElement(By.Id("add-to-cart-sauce-labs-backpack"));
    private IWebElement AddBikeLightButton => WebDriver.FindElement(By.Id("add-to-cart-sauce-labs-bike-light"));
    private IWebElement SortDropdown => WebDriver.FindElement(By.CssSelector("[data-test='product-sort-container']"));
    private IReadOnlyCollection<IWebElement> InventoryItemNames => WebDriver.FindElements(By.ClassName("inventory_item_name"));

    public string PageTitleText => PageTitle.Text;
    public string CurrentUrl => WebDriver.Url;

    public ProductsPage(IWebDriver webDriver)
    {
        WebDriver = webDriver;
        Header = new HeaderComponent(webDriver);
    }

    public void AddBackpackToCart()
    {
        AddBackpackButton.Click();
    }

    public void AddBikeLightToCart()
    {
        AddBikeLightButton.Click();
    }

    // Challenge 1 extension: Sort products using Selenium's SelectElement helper
    public void SortByValue(string sortValue)
    {
        SelectElement select = new SelectElement(SortDropdown);
        select.SelectByValue(sortValue);
    }

    public string GetFirstProductName()
    {
        return InventoryItemNames.First().Text;
    }

    public void WaitForFirstProductName(string expectedName, int timeoutSeconds = 5)
    {
        WebDriverWait wait = new(WebDriver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(_ => InventoryItemNames.FirstOrDefault()?.Text == expectedName);
    }
}

