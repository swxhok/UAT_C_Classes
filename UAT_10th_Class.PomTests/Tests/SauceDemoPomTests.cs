using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UAT_10th_Class.PomTests.PageObjects.SauceDemo;

namespace UAT_10th_Class.PomTests.Tests;

// ==========================================
// RUNNABLE LESSON 10 POM SUITE (SauceDemo + Challenge 1)
// ==========================================
// Compare this file with UAT_SeleniumDemo.Tests/SauceDemoTests.cs!
// Notice:
//   1. ZERO 'By.Id', 'By.ClassName', or 'By.CssSelector' locators appear here.
//   2. Every test reads like plain English user steps.
//   3. All assertions stay in the test class, while all Selenium mechanics live in PageObjects/.
[TestClass]
[DoNotParallelize] // Prevents multiple headed Chrome windows from stealing focus from each other
public class SauceDemoPomTests
{
    private ChromeDriver _webDriver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        ChromeOptions options = new();
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        _webDriver = new ChromeDriver(options);
        _webDriver.Manage().Window.Maximize();
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _webDriver?.Quit();
        _webDriver?.Dispose();
    }

    // 1. Valid Login using LoginPage + ProductsPage
    [TestMethod]
    [TestCategory("POM")]
    public void Login_WithValidCredentials_LandsOnProductsPage()
    {
        // Arrange
        LoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();

        // Act
        loginPage.Login("standard_user", "secret_sauce");

        // Assert
        ProductsPage productsPage = new(_webDriver);
        Assert.AreEqual("Products", productsPage.PageTitleText);
        Assert.Contains("inventory.html", productsPage.CurrentUrl);
    }

    // 2. Data-Driven Invalid Logins reusing LoginPage
    [TestMethod]
    [TestCategory("POM")]
    [DataRow("standard_user", "wrong_password", "Username and password do not match")]
    [DataRow("locked_out_user", "secret_sauce", "Sorry, this user has been locked out")]
    [DataRow("", "secret_sauce", "Username is required")]
    public void Login_WithInvalidCredentials_DisplaysExpectedError(
        string username,
        string password,
        string expectedErrorPart)
    {
        // Arrange
        LoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();

        // Act
        loginPage.Login(username, password);

        // Assert
        Assert.IsTrue(loginPage.IsErrorMessageDisplayed());
        Assert.Contains(expectedErrorPart, loginPage.ErrorMessageText);
    }

    // 3. Multi-Page + Sub-Page Object (HeaderComponent) Flow
    [TestMethod]
    [TestCategory("POM")]
    public void AddMultipleItems_UpdatesHeaderBadgeAndListsBothInCart()
    {
        // Arrange
        LoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();
        loginPage.Login("standard_user", "secret_sauce");

        ProductsPage productsPage = new(_webDriver);

        // Act: Add two items and open the cart via the Header sub-Page Object
        productsPage.AddBackpackToCart();
        productsPage.AddBikeLightToCart();

        productsPage.Header.WaitForCartItemCount(2);
        Assert.AreEqual(2, productsPage.Header.GetCartItemCount());

        CartPage cartPage = productsPage.Header.ClickCartIcon();

        // Assert
        Assert.AreEqual("Your Cart", cartPage.PageTitleText);
        Assert.IsTrue(cartPage.ContainsItem("Sauce Labs Backpack"));
        Assert.IsTrue(cartPage.ContainsItem("Sauce Labs Bike Light"));
    }

    // 4. Challenge 1: Additional test reusing & extending CartPage (removing an item)
    [TestMethod]
    [TestCategory("POM")]
    public void RemoveItemFromCart_DecrementsCartBadgeAndRemovesItem()
    {
        // Arrange:Note how fast it is to write new tests by reusing existing Page Objects!
        LoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();
        loginPage.Login("standard_user", "secret_sauce");

        ProductsPage productsPage = new(_webDriver);
        productsPage.AddBackpackToCart();
        CartPage cartPage = productsPage.Header.ClickCartIcon();

        // Act
        cartPage.RemoveBackpack();

        // Assert: Wait explicitly for the badge and item to be removed from the DOM
        cartPage.Header.WaitForCartItemCount(0);
        cartPage.WaitForItemRemoved("Sauce Labs Backpack");

        Assert.AreEqual(0, cartPage.Header.GetCartItemCount());
        Assert.IsFalse(cartPage.ContainsItem("Sauce Labs Backpack"));
    }

    // 5. Challenge 1: Additional test extending ProductsPage (sorting products Z to A)
    [TestMethod]
    [TestCategory("POM")]
    public void SortProducts_NameZToA_PlacesTestAllTheThingsShirtFirst()
    {
        // Arrange
        LoginPage loginPage = new(_webDriver);
        loginPage.NavigateToPage();
        loginPage.Login("standard_user", "secret_sauce");

        ProductsPage productsPage = new(_webDriver);

        // Act
        productsPage.SortByValue("za");

        // Assert: Wait explicitly for the DOM to reorder before reading the first product name
        productsPage.WaitForFirstProductName("Test.allTheThings() T-Shirt (Red)");
        Assert.AreEqual("Test.allTheThings() T-Shirt (Red)", productsPage.GetFirstProductName());
    }
}

