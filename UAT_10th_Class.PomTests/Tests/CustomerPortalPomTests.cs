using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UAT_10th_Class.PomTests.PageObjects.CustomerPortal;

namespace UAT_10th_Class.PomTests.Tests;

// ==========================================
// LAB 10: REFACTORED CUSTOMER PORTAL TESTS USING POM
// ==========================================
// Compare this with Lab 9's CustomerPortalTests.cs:
// Notice there are NO 'By.Id', 'By.Name', or 'IWebElement' calls anywhere in this test class!
[TestClass]
[DoNotParallelize]
public class CustomerPortalPomTests
{
    private ChromeDriver _webDriver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _webDriver = new ChromeDriver();
        _webDriver.Manage().Window.Maximize();
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
    }

    [TestCleanup]
    public void TestCleanUp()
    {
        _webDriver?.Quit();
        _webDriver?.Dispose();
    }

    [TestMethod]
    [TestCategory("CustomerPortal")]
    public void NavigateToCustomerPortal_DisplaysWelcomeBanner()
    {
        // Arrange
        CustomerPortalPageObject portalPage = new(_webDriver);

        // Act
        portalPage.NavigateToPage();
        portalPage.ClickAcceptCookiesButton();

        // Assert
        Assert.AreEqual("Welcome to Skipton Online", portalPage.WelcomeBannerText);
    }

    [TestMethod]
    [TestCategory("CustomerPortal")]
    public void EnterLoginId_PopulatesLoginIdField()
    {
        // Arrange
        CustomerPortalPageObject portalPage = new(_webDriver);
        portalPage.NavigateToPage();
        portalPage.ClickAcceptCookiesButton();
        portalPage.ClickUseSkiptonOnlineButton();

        // Act
        portalPage.EnterLoginId("Hello");

        // Assert
        Assert.AreEqual("Hello", portalPage.LoginIdValue);
    }

    [TestMethod]
    [TestCategory("CustomerPortal")]
    public void IncorrectCredentials_DisplaysSecurityErrorMessage()
    {
        // Arrange
        CustomerPortalPageObject portalPage = new(_webDriver);
        portalPage.NavigateToPage();
        portalPage.ClickAcceptCookiesButton();
        portalPage.ClickUseSkiptonOnlineButton();

        // Act: Uses the combined Login(...) method on the Page Object
        portalPage.Login("IncorrectLoginId", "Password01");

        // Assert
        Assert.IsTrue(portalPage.IsSecurityDetailsIncorrectMessageDisplayed());
        Assert.AreEqual(
            "One or more of your security details are incorrect.",
            portalPage.SecurityDetailsIncorrectMessageText);
    }
}

