using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UAT_11th_Class.WaitsAndXPathTests.PageObjects.SauceDemo;

namespace UAT_11th_Class.WaitsAndXPathTests.Tests;

// ==========================================
// RUNNABLE LESSON 11 SUITE: XPATHS, WAITS & EXPECTED CONDITIONS WITH POM
// ==========================================
[TestClass]
[DoNotParallelize] // Prevents multiple headed Chrome windows from stealing focus from each other
public class SauceDemoWaitsAndXPathTests
{
    private IWebDriver _webDriver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _webDriver = new ChromeDriver();
        _webDriver.Manage().Window.Maximize();

        // Implicit Wait (Lesson 11 Slide 10): short global fallback wait
        // Note: We keep ImplicitWait short (3s) and rely on Explicit Waits inside our Page Objects!
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _webDriver?.Quit();
        _webDriver?.Dispose();
    }

    // 1. Demonstrates exact text() and partial contains(text(), ...) XPaths + Explicit Waits
    [TestMethod]
    [TestCategory("WaitsAndXPath")]
    public void LoginPageLogo_LocatedByExactAndPartialTextXPath_MatchesExpectedText()
    {
        // Arrange
        SauceDemoLoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();

        // Act
        string exactLogoText = loginPage.GetLogoTextExact();
        bool hasPartialLogoText = loginPage.WaitForLogoPartialText("Swag");

        // Assert
        Assert.AreEqual("Swag Labs", exactLogoText);
        Assert.IsTrue(hasPartialLogoText);
    }

    // 2. Demonstrates @id, @name, and @data-test attribute XPaths on the same input field
    [TestMethod]
    [TestCategory("WaitsAndXPath")]
    public void UsernameField_LocatedByIdNameAndDataTestXPaths_ReadsEnteredValue()
    {
        // Arrange
        SauceDemoLoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();

        // Act
        loginPage.EnterUsernameByIdXPath("standard_user");
        string valueByName = loginPage.GetUsernameValueByNameXPath();
        bool visibleByDataTest = loginPage.IsUsernameVisibleByDataTestXPath();

        // Assert
        Assert.AreEqual("standard_user", valueByName);
        Assert.IsTrue(visibleByDataTest);
    }

    // 3. Demonstrates Explicit Waits: ElementIsVisible, ElementToBeClickable, InvisibilityOfElementLocated
    [TestMethod]
    [TestCategory("WaitsAndXPath")]
    public void InvalidLoginErrorBanner_CanBeDismissed_AndBecomesInvisible()
    {
        // Arrange
        SauceDemoLoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();

        // Act: Trigger an error, verify it's visible, then dismiss it and wait until it disappears
        loginPage.LoginAs("standard_user", "wrong_password");
        string errorText = loginPage.GetErrorBannerText();
        bool bannerIsNowHidden = loginPage.DismissErrorAndWaitUntilHidden();

        // Assert
        Assert.Contains("Username and password do not match", errorText);
        Assert.IsTrue(bannerIsNowHidden);
    }

    // 4. Demonstrates parent ('/..') and child ('/') XPath navigation + TextToBePresentInElementLocated
    [TestMethod]
    [TestCategory("WaitsAndXPath")]
    public void AddProductUsingParentChildXPath_UpdatesCartBadgeToOne()
    {
        // Arrange
        SauceDemoLoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();
        SauceDemoProductsPage productsPage = loginPage.LoginAs("standard_user", "secret_sauce");

        // Act
        string title = productsPage.WaitForPageTitle();
        productsPage.AddProductToCartByName("Sauce Labs Backpack");
        bool badgeShowsOne = productsPage.WaitForCartBadgeCount("1");

        // Assert
        Assert.AreEqual("Products", title);
        Assert.IsTrue(badgeShowsOne);
    }
}

