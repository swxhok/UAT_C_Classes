using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UAT_11th_Class.WaitsAndXPathTests.Helpers;

namespace UAT_11th_Class.WaitsAndXPathTests.PageObjects.SauceDemo;

// ==========================================
// RUNNABLE DEMO PAGE OBJECT 2: PRODUCTS PAGE (Child '/' & Parent '/..' XPaths + Explicit Waits)
// ==========================================
public class SauceDemoProductsPage
{
    private readonly IWebDriver _webDriver;
    private readonly WebDriverWait _wait;

    // Relative XPath using tag + text()
    private static readonly By ProductsHeadingBy =
        By.XPath("//span[text()=\"Products\"]");

    // Relative XPath using child '/' navigation (from the cart link directly down to its badge span)
    private static readonly By CartBadgeByChildXPath =
        By.XPath("//a[@class=\"shopping_cart_link\"]/span[contains(@class,\"shopping_cart_badge\")]");

    public SauceDemoProductsPage(IWebDriver webDriver, int explicitWaitSeconds = 15)
    {
        _webDriver = webDriver;
        _wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(explicitWaitSeconds));
    }

    // Explicit Wait: confirms the Products page heading is visible after login
    public string WaitForPageTitle()
    {
        IWebElement heading = _wait.Until(ExpectedConditions.ElementIsVisible(ProductsHeadingBy));
        return heading.Text;
    }

    // Demonstrates parent '/..' navigation in XPath:
    // Finds the product name div by text(), walks up to its card container via '/../../..',
    // and clicks the "Add to cart" button inside that exact product card!
    public void AddProductToCartByName(string productName)
    {
        By addButtonBy = By.XPath(
            $"//div[text()=\"{productName}\"]/../../..//button[contains(text(),\"Add to cart\")]");

        IWebElement addButton = _wait.Until(ExpectedConditions.ElementToBeClickable(addButtonBy));
        addButton.Click();
    }

    // Explicit Wait: waits until the cart badge shows the expected count text
    public bool WaitForCartBadgeCount(string expectedCount)
    {
        return _wait.Until(ExpectedConditions.TextToBePresentInElementLocated(CartBadgeByChildXPath, expectedCount));
    }
}

