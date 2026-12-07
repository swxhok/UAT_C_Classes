using System;
using OpenQA.Selenium;

namespace UAT_11th_Class.WaitsAndXPathTests.Helpers;

// ==========================================
// SELENIUM 4 EXPECTED CONDITIONS HELPER
// ==========================================
// Note: The older NuGet packages 'DotNetSeleniumExtras.WaitHelpers' (Selenium 3) and
// 'SeleniumExtras.WaitHelpers' (Selenium 4.0) do not binary-match Selenium.WebDriver 4.54+.
// In modern Selenium 4, WebDriverWait.Until(...) accepts any Func<IWebDriver, TResult> lambda.
// Wrapping common conditions here keeps the exact Lesson 11 readability with zero legacy dependencies!
public static class ExpectedConditions
{
    public static Func<IWebDriver, IWebElement?> ElementIsVisible(By locator)
    {
        return driver =>
        {
            try
            {
                IWebElement element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        };
    }

    public static Func<IWebDriver, IWebElement?> ElementToBeClickable(By locator)
    {
        return driver =>
        {
            try
            {
                IWebElement element = driver.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        };
    }

    public static Func<IWebDriver, bool> TextToBePresentInElementLocated(By locator, string text)
    {
        return driver =>
        {
            try
            {
                IWebElement element = driver.FindElement(locator);
                return element.Displayed && element.Text.Contains(text, StringComparison.Ordinal);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        };
    }

    public static Func<IWebDriver, bool> InvisibilityOfElementLocated(By locator)
    {
        return driver =>
        {
            try
            {
                IWebElement element = driver.FindElement(locator);
                return !element.Displayed;
            }
            catch (NoSuchElementException)
            {
                return true;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        };
    }
}

