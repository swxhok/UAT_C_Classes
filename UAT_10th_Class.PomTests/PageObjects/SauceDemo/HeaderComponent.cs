using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UAT_10th_Class.PomTests.PageObjects.SauceDemo;

// ==========================================
// SUB-PAGE OBJECT (COMPONENT): HEADER BAR
// ==========================================
// Lesson 10 teaches that a Page Object doesn't have to be an entire webpage —
// shared sections (like a top navigation/cart bar) can be their own Page Object
// and exposed as a property on parent pages!
public class HeaderComponent
{
    protected IWebDriver WebDriver { get; }

    private IWebElement CartLink => WebDriver.FindElement(By.ClassName("shopping_cart_link"));
    private IReadOnlyCollection<IWebElement> CartBadges => WebDriver.FindElements(By.ClassName("shopping_cart_badge"));

    public HeaderComponent(IWebDriver webDriver)
    {
        WebDriver = webDriver;
    }

    // Returns 0 when the cart badge isn't shown, or the parsed badge number when items are in the cart
    public int GetCartItemCount()
    {
        foreach (IWebElement badge in CartBadges)
        {
            if (int.TryParse(badge.Text, out int count))
            {
                return count;
            }
        }

        return 0;
    }

    public void WaitForCartItemCount(int expectedCount, int timeoutSeconds = 5)
    {
        TimeSpan previousImplicitWait = WebDriver.Manage().Timeouts().ImplicitWait;
        WebDriver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;

        try
        {
            WebDriverWait wait = new(WebDriver, TimeSpan.FromSeconds(timeoutSeconds));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(_ => GetCartItemCount() == expectedCount);
        }
        finally
        {
            WebDriver.Manage().Timeouts().ImplicitWait = previousImplicitWait;
        }
    }

    public CartPage ClickCartIcon()
    {
        CartLink.Click();
        WebDriverWait wait = new(WebDriver, TimeSpan.FromSeconds(10));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        wait.Until(driver =>
            driver.Url.Contains("cart.html") &&
            driver.FindElement(By.ClassName("title")).Text == "Your Cart");
        return new CartPage(WebDriver);
    }
}

