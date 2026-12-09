using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UAT_10th_Class.PomTests.PageObjects.CustomerPortal;

// ==========================================
// LAB 10: CUSTOMER PORTAL PAGE OBJECT
// ==========================================
// Encapsulates all URLs, Selenium locators, and actions for the Customer Portal Sign-Up / Login page.
// Notice there are NO MSTest Assert statements here — assertions belong in the Test Class.
public class CustomerPortalPageObject
{
    public IWebDriver WebDriver { get; }

    // Page metadata properties
    public string Url => "https://uat1-secure.skipton.co.uk/";
    public string Title => "Login | Sign Up - Skipton Online";

    // Private element properties (hidden from test classes so locators live in ONE place)
    private IWebElement AcceptCookiesButton => WebDriver.FindElement(By.Id("onetrust-accept-btn-handler"));
    private IWebElement UseSkiptonOnlineButton =>
        WebDriver.FindElement(By.XPath("//*[self::a or self::button][contains(., 'I use Skipton Online')]"));
    private IWebElement LoginIdTextBox => WebDriver.FindElement(By.Name("LoginId"));
    private IWebElement PasswordTextBox => WebDriver.FindElement(By.Id("Password"));
    private IWebElement LoginButton => WebDriver.FindElement(By.CssSelector("form[action='/portal/SignUp/Login'] button"));
    private IWebElement WelcomeBanner => WebDriver.FindElement(By.TagName("h1"));
    private IWebElement SecurityDetailsIncorrectMessage =>
        WebDriver.FindElement(By.CssSelector(".alert.alert-danger[role='alert']"));

    // Public read-only properties exposing text/values to assertions in Test Classes
    public string WelcomeBannerText => WelcomeBanner.Text;
    public string LoginIdValue => LoginIdTextBox.GetAttribute("value") ?? string.Empty;
    public string SecurityDetailsIncorrectMessageText => SecurityDetailsIncorrectMessage.Text.Trim();

    // Constructor: receives the active browser driver from the test
    public CustomerPortalPageObject(IWebDriver webDriver)
    {
        WebDriver = webDriver;
    }

    // --- Page Action Methods ---
    public void NavigateToPage()
    {
        WebDriver.Navigate().GoToUrl(Url);
    }

    public void ClickAcceptCookiesButton()
    {
        AcceptCookiesButton.Click();
    }

    public void ClickUseSkiptonOnlineButton()
    {
        UseSkiptonOnlineButton.Click();
    }

    public void EnterLoginId(string loginId)
    {
        LoginIdTextBox.Clear();
        LoginIdTextBox.SendKeys(loginId);
    }

    public void EnterPassword(string password)
    {
        PasswordTextBox.Clear();
        PasswordTextBox.SendKeys(password);
    }

    public void ClickLoginButton()
    {
        LoginButton.Click();
    }

    // Combined workflow method (as shown in Lesson 10 slides)
    public void Login(string loginId, string password)
    {
        EnterLoginId(loginId);
        EnterPassword(password);
        ClickLoginButton();
    }

    // Waits explicitly for the hidden '.alert.alert-danger' div to become visible after login submits
    public bool IsSecurityDetailsIncorrectMessageDisplayed()
    {
        WebDriverWait wait = new(WebDriver, TimeSpan.FromSeconds(10));
        try
        {
            return wait.Until(_ =>
                SecurityDetailsIncorrectMessage.Displayed &&
                !string.IsNullOrWhiteSpace(SecurityDetailsIncorrectMessage.Text));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}

