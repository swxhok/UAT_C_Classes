using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UAT_11th_Class.WaitsAndXPathTests.PageObjects.CustomerPortal;

namespace UAT_11th_Class.WaitsAndXPathTests.Tests;

// ==========================================
// LAB 11: CUSTOMER PORTAL TESTS (XPaths + Implicit & Explicit Waits)
// ==========================================
[TestClass]
[DoNotParallelize] // Prevents multiple headed Chrome windows from stealing focus from each other
public class CustomerPortalWaitsAndXPathTests
{
    private IWebDriver _webDriver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _webDriver = new ChromeDriver();
        _webDriver.Manage().Window.Maximize();

        // Lab 11 Step 2: Implicit Wait (applies globally for the lifetime of the browser)
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _webDriver?.Quit();
        _webDriver?.Dispose();
    }

    [TestMethod]
    [TestCategory("CustomerPortal")]
    public void WelcomeBanner_FoundWithExactAndPartialXPath_DisplaysExpectedText()
    {
        // Arrange
        CustomerPortalPage portalPage = new(_webDriver);
        portalPage.NavigateToPage();
        portalPage.ClickAcceptCookies();

        // Act
        string exactBannerText = portalPage.GetWelcomeBannerTextExact();
        bool hasPartialText = portalPage.WaitForWelcomeBannerPartialText("Welcome to");

        // Assert
        Assert.AreEqual("Welcome to Skipton Online", exactBannerText);
        Assert.IsTrue(hasPartialText);
    }

    [TestMethod]
    [TestCategory("CustomerPortal")]
    public void LoginIdField_LocatedByIdNameAndDataBindXPaths_AcceptsInputAndClicksLogin()
    {
        // Arrange
        CustomerPortalPage portalPage = new(_webDriver);
        portalPage.NavigateToPage();
        portalPage.ClickAcceptCookies();
        portalPage.ClickUseSkiptonOnline();

        // Act
        portalPage.EnterLoginIdUsingIdXPath("TestUser123");
        string valueReadByNameXPath = portalPage.GetLoginIdValueUsingNameXPath();
        bool visibleByDataBindXPath = portalPage.IsLoginIdVisibleUsingDataBindXPath();

        portalPage.EnterPassword("Password01");
        portalPage.ClickLoginButton();

        // Assert
        Assert.AreEqual("TestUser123", valueReadByNameXPath);
        Assert.IsTrue(visibleByDataBindXPath);
    }
}

