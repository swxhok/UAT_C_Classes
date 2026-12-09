using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UAT_9th_Class.SeleniumTests;

[TestClass]
[DoNotParallelize] // Prevents multiple headed Chrome windows from stealing focus from each other
public class CustomerPortalTests
{
    private const string PortalUrl = "https://uat1-secure.skipton.co.uk/";

    private IWebDriver WebDriver = null!;

    // Runs BEFORE each [TestMethod] to launch a fresh Chrome browser
    [TestInitialize]
    public void TestInitialize()
    {
        WebDriver = new ChromeDriver();
        WebDriver.Manage().Window.Maximize();
        WebDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
    }

    // Runs AFTER each [TestMethod] to close the browser cleanly
    [TestCleanup]
    public void TestCleanUp()
    {
        WebDriver?.Quit();
        WebDriver?.Dispose();
    }

    // ==========================================
    // LAB 9: NAVIGATE & ACCEPT COOKIES
    // ==========================================
    [TestMethod]
    [TestCategory("Selenium")]
    public void NavigateToCustomerPortal()
    {
        // 1. Navigate to the Customer Portal URL
        WebDriver.Navigate().GoToUrl(PortalUrl);

        // 2. Find and click the Accept Cookies button
        IWebElement acceptCookiesButton = WebDriver.FindElement(By.Id("onetrust-accept-btn-handler"));
        acceptCookiesButton.Click();
    }

    // ==========================================
    // CHALLENGE 1: SEND TEXT TO LOGIN ID FIELD
    // ==========================================
    [TestMethod]
    [TestCategory("Selenium")]
    public void EnterLoginId_PopulatesInputField()
    {
        // Arrange
        WebDriver.Navigate().GoToUrl(PortalUrl);
        WebDriver.FindElement(By.Id("onetrust-accept-btn-handler")).Click();
        WebDriver.FindElement(By.XPath("//*[self::a or self::button][contains(., 'I use Skipton Online')]")).Click();

        // Act
        IWebElement loginIdField = WebDriver.FindElement(By.Name("LoginId"));
        loginIdField.SendKeys("Hello");

        // Assert
        Assert.AreEqual("Hello", loginIdField.GetAttribute("value"));
    }

    // ==========================================
    // CHALLENGE 2: VERIFY WELCOME BANNER TEXT
    // ==========================================
    [TestMethod]
    [TestCategory("Selenium")]
    public void WelcomeBanner_DisplaysExpectedHeading()
    {
        // Arrange
        WebDriver.Navigate().GoToUrl(PortalUrl);
        WebDriver.FindElement(By.Id("onetrust-accept-btn-handler")).Click();

        // Act: Use a relative selector (By.TagName) rather than a brittle absolute XPath
        IWebElement welcomeBanner = WebDriver.FindElement(By.TagName("h1"));
        string welcomeBannerText = welcomeBanner.Text;

        // Assert
        Assert.AreEqual("Welcome to Skipton Online", welcomeBannerText);
    }
}

