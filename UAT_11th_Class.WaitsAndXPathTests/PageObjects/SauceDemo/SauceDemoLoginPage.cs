using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UAT_11th_Class.WaitsAndXPathTests.Helpers;

namespace UAT_11th_Class.WaitsAndXPathTests.PageObjects.SauceDemo;

// ==========================================
// RUNNABLE DEMO PAGE OBJECT 1: LOGIN PAGE (Relative XPaths + Explicit Waits)
// ==========================================
public class SauceDemoLoginPage
{
    private readonly IWebDriver _webDriver;
    private readonly WebDriverWait _wait;

    public string Url => "https://www.saucedemo.com/";

    // Relative XPaths demonstrating exact text(), contains(text(), ...), @id, @name, and @data-test
    private static readonly By LogoExactTextBy =
        By.XPath("//div[text()=\"Swag Labs\"]");

    private static readonly By LogoPartialTextBy =
        By.XPath("//div[contains(text(),\"Swag\")]");

    private static readonly By UsernameByIdXPath =
        By.XPath("//input[@id=\"user-name\"]");

    private static readonly By UsernameByNameXPath =
        By.XPath("//input[@name=\"user-name\"]");

    private static readonly By UsernameByDataTestXPath =
        By.XPath("//*[@data-test=\"username\"]");

    private static readonly By PasswordByIdXPath =
        By.XPath("//input[@id=\"password\"]");

    private static readonly By LoginButtonByXPath =
        By.XPath("//input[@id=\"login-button\"]");

    private static readonly By ErrorBannerByXPath =
        By.XPath("//h3[@data-test=\"error\"]");

    private static readonly By DismissErrorButtonByXPath =
        By.XPath("//button[@class=\"error-button\"]");

    public SauceDemoLoginPage(IWebDriver webDriver, int explicitWaitSeconds = 15)
    {
        _webDriver = webDriver;
        _wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(explicitWaitSeconds));
    }

    public void NavigateToPage()
    {
        _webDriver.Navigate().GoToUrl(Url);
    }

    // ExpectedConditions.ElementIsVisible
    public string GetLogoTextExact()
    {
        IWebElement logo = _wait.Until(ExpectedConditions.ElementIsVisible(LogoExactTextBy));
        return logo.Text;
    }

    // ExpectedConditions.TextToBePresentInElementLocated
    public bool WaitForLogoPartialText(string expectedPartialText)
    {
        return _wait.Until(ExpectedConditions.TextToBePresentInElementLocated(LogoPartialTextBy, expectedPartialText));
    }

    // Demonstrates @id, @name, and @data-test attribute XPaths on the same input element
    public void EnterUsernameByIdXPath(string username)
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(UsernameByIdXPath));
        input.Clear();
        input.SendKeys(username);
    }

    public string GetUsernameValueByNameXPath()
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(UsernameByNameXPath));
        return input.GetAttribute("value") ?? string.Empty;
    }

    public bool IsUsernameVisibleByDataTestXPath()
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(UsernameByDataTestXPath));
        return input.Displayed;
    }

    public void EnterPassword(string password)
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(PasswordByIdXPath));
        input.Clear();
        input.SendKeys(password);
    }

    // ExpectedConditions.ElementToBeClickable
    public void ClickLoginButton()
    {
        IWebElement button = _wait.Until(ExpectedConditions.ElementToBeClickable(LoginButtonByXPath));
        button.Click();
    }

    public SauceDemoProductsPage LoginAs(string username, string password)
    {
        EnterUsernameByIdXPath(username);
        EnterPassword(password);
        ClickLoginButton();
        return new SauceDemoProductsPage(_webDriver);
    }

    public string GetErrorBannerText()
    {
        IWebElement error = _wait.Until(ExpectedConditions.ElementIsVisible(ErrorBannerByXPath));
        return error.Text;
    }

    // Clicks the 'X' on the error banner, then waits for ExpectedConditions.InvisibilityOfElementLocated
    public bool DismissErrorAndWaitUntilHidden()
    {
        IWebElement closeButton = _wait.Until(ExpectedConditions.ElementToBeClickable(DismissErrorButtonByXPath));
        closeButton.Click();
        return _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(ErrorBannerByXPath));
    }
}

