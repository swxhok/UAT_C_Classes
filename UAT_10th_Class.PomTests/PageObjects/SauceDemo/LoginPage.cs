using OpenQA.Selenium;

namespace UAT_10th_Class.PomTests.PageObjects.SauceDemo;

// ==========================================
// PAGE OBJECT 1: LOGIN PAGE (SauceDemo)
// ==========================================
public class LoginPage
{
    public IWebDriver WebDriver { get; }

    public string Url => "https://www.saucedemo.com/";

    // Private web elements (locators kept in one central place)
    private IWebElement UsernameInput => WebDriver.FindElement(By.Id("user-name"));
    private IWebElement PasswordInput => WebDriver.FindElement(By.Id("password"));
    private IWebElement LoginButton => WebDriver.FindElement(By.Id("login-button"));
    private IWebElement ErrorMessageBanner => WebDriver.FindElement(By.CssSelector("[data-test='error']"));

    // Public read-only property for reading the error text in test assertions
    public string ErrorMessageText => ErrorMessageBanner.Text;

    public LoginPage(IWebDriver webDriver)
    {
        WebDriver = webDriver;
    }

    public void NavigateToPage()
    {
        WebDriver.Navigate().GoToUrl(Url);
    }

    public void EnterUsername(string username)
    {
        UsernameInput.Clear();
        UsernameInput.SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        PasswordInput.Clear();
        PasswordInput.SendKeys(password);
    }

    public void ClickLoginButton()
    {
        LoginButton.Click();
    }

    // Combined login action
    public void Login(string username, string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLoginButton();
    }

    public bool IsErrorMessageDisplayed()
    {
        return ErrorMessageBanner.Displayed;
    }
}

