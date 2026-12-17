using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UAT_11th_Class.WaitsAndXPathTests.Helpers;

namespace UAT_11th_Class.WaitsAndXPathTests.PageObjects.CustomerPortal;

// ==========================================
// LAB 11: CUSTOMER PORTAL PAGE OBJECT (Relative XPaths + Explicit Waits)
// ==========================================
public class CustomerPortalPage
{
    private readonly IWebDriver _webDriver;
    private readonly WebDriverWait _wait;

    public static string Url => "https://secure.skipton.co.uk/";

    // --- Lab 11 Relative XPath Locators ---
    // 1. Tag name + exact text() match
    private static readonly By WelcomeBannerExactBy =
        By.XPath("//h1[text()=\"Welcome to Skipton Online\"]");

    // 2. Tag name + partial text match using contains(text(), ...)
    private static readonly By WelcomeBannerPartialBy =
        By.XPath("//h1[contains(text(),\"Welcome to\")]");

    // 3. Login ID input located by @id, @name, and @data-bind attributes (Lab 11 Step 8)
    private static readonly By LoginIdByIdXPath =
        By.XPath("//input[@id=\"LoginId\"]");

    private static readonly By LoginIdByNameXPath =
        By.XPath("//input[@name=\"LoginId\"]");

    private static readonly By LoginIdByDataBindXPath =
        By.XPath("//*[@data-bind=\"value:loginId.loginId\"]");

    // 4. Other page controls using relative XPaths
    private static readonly By AcceptCookiesButtonBy =
        By.XPath("//button[@id=\"onetrust-accept-btn-handler\"]");

    private static readonly By UseSkiptonOnlineButtonBy =
        By.XPath("//*[self::a or self::button][contains(.,\"I use Skipton Online\")]");

    private static readonly By PasswordInputBy =
        By.XPath("//input[@id=\"Password\"]");

    private static readonly By LoginButtonBy =
        By.XPath("//button[contains(.,\"Log in\")]");

    public CustomerPortalPage(IWebDriver webDriver, int explicitWaitSeconds = 30)
    {
        _webDriver = webDriver;
        _wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(explicitWaitSeconds));
    }

    public void NavigateToPage()
    {
        _webDriver.Navigate().GoToUrl(Url);
    }

    // Explicit Wait: wait until the cookie button is clickable before clicking
    public void ClickAcceptCookies()
    {
        IWebElement acceptButton = _wait.Until(ExpectedConditions.ElementToBeClickable(AcceptCookiesButtonBy));
        acceptButton.Click();
    }

    // Explicit Wait: click through the portal selector screen to the classic Skipton Online login form
    public void ClickUseSkiptonOnline()
    {
        IWebElement button = _wait.Until(ExpectedConditions.ElementToBeClickable(UseSkiptonOnlineButtonBy));
        button.Click();
    }

    // Explicit Wait: wait until the welcome banner is visible (exact text XPath)
    public string GetWelcomeBannerTextExact()
    {
        IWebElement banner = _wait.Until(ExpectedConditions.ElementIsVisible(WelcomeBannerExactBy));
        return banner.Text;
    }

    // Explicit Wait: wait until partial text "Welcome to" is present in the element
    public bool WaitForWelcomeBannerPartialText(string expectedText)
    {
        return _wait.Until(ExpectedConditions.TextToBePresentInElementLocated(WelcomeBannerPartialBy, expectedText));
    }

    // Lab 11 Step 8: Demonstrates locating the Login ID field via @id, @name, or @data-bind XPath
    public void EnterLoginIdUsingIdXPath(string loginId)
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(LoginIdByIdXPath));
        input.Clear();
        input.SendKeys(loginId);
    }

    public string GetLoginIdValueUsingNameXPath()
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(LoginIdByNameXPath));
        return input.GetAttribute("value") ?? string.Empty;
    }

    public bool IsLoginIdVisibleUsingDataBindXPath()
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(LoginIdByDataBindXPath));
        return input.Displayed;
    }

    public void EnterPassword(string password)
    {
        IWebElement input = _wait.Until(ExpectedConditions.ElementIsVisible(PasswordInputBy));
        input.Clear();
        input.SendKeys(password);
    }

    // Lab 11 Explicit Wait Step 3: wait until Log in button is clickable, then click it
    public void ClickLoginButton()
    {
        IWebElement loginButton = _wait.Until(ExpectedConditions.ElementToBeClickable(LoginButtonBy));
        loginButton.Click();
    }
}

