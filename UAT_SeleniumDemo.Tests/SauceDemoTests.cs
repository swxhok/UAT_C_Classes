using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UAT_SeleniumDemo.Tests;

[TestClass]
[DoNotParallelize] // Prevents multiple headed Chrome windows from stealing focus from each other
public class SauceDemoTests
{
    // Public practice store built specifically for learning Selenium automation
    private const string BaseUrl = "https://www.saucedemo.com/";

    private ChromeDriver _driver = null!;

    // ==========================================
    // SETUP & TEARDOWN (Runs before/after every test)
    // ==========================================
    [TestInitialize]
    public void TestInitialize()
    {
        // Launch a fresh Google Chrome browser for each test
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();

        // Wait up to 10 seconds when looking for an element on the page
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Always close the browser when the test finishes (even if it fails)
        _driver?.Quit();
        _driver?.Dispose();
    }

    // ==========================================
    // TEST 1: POSITIVE LOGIN (Navigate, Type, Click, Assert)
    // ==========================================
    [TestMethod]
    [TestCategory("Login")]
    public void Login_WithValidCredentials_ShowsProductsPage()
    {
        // Arrange: Open the website
        _driver.Navigate().GoToUrl(BaseUrl);

        // Act: Find the boxes by their HTML 'id', type into them, and click Login
        IWebElement usernameBox = _driver.FindElement(By.Id("user-name"));
        IWebElement passwordBox = _driver.FindElement(By.Id("password"));
        IWebElement loginButton = _driver.FindElement(By.Id("login-button"));

        usernameBox.SendKeys("standard_user");
        passwordBox.SendKeys("secret_sauce");
        loginButton.Click();

        // Assert: Verify we landed on the Products page
        IWebElement pageTitle = _driver.FindElement(By.ClassName("title"));
        Assert.AreEqual("Products", pageTitle.Text);
        Assert.Contains("inventory.html", _driver.Url);
    }

    // ==========================================
    // TEST 2: NEGATIVE LOGIN (Data-Driven with [DataRow])
    // ==========================================
    [TestMethod]
    [TestCategory("Login")]
    [DataRow("standard_user", "wrong_password", "Username and password do not match")]
    [DataRow("locked_out_user", "secret_sauce", "Sorry, this user has been locked out")]
    [DataRow("", "secret_sauce", "Username is required")]
    public void Login_WithInvalidCredentials_ShowsExpectedError(
        string username,
        string password,
        string expectedErrorPart)
    {
        // Arrange & Act: Use our helper method to attempt a login
        LoginAs(username, password);

        // Assert: Read the error banner using a CSS selector and check its message
        IWebElement errorBanner = _driver.FindElement(By.CssSelector("[data-test='error']"));
        Assert.Contains(expectedErrorPart, errorBanner.Text);
    }

    // ==========================================
    // TEST 3: E-COMMERCE FLOW (Add to Cart & Verify)
    // ==========================================
    [TestMethod]
    [TestCategory("Cart")]
    public void AddBackpackToCart_UpdatesBadgeAndAppearsInCart()
    {
        // Arrange: Log in first using our reusable helper method
        LoginAs("standard_user", "secret_sauce");

        // Act: Add the backpack to the cart, then open the cart page
        _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();

        IWebElement cartBadge = _driver.FindElement(By.ClassName("shopping_cart_badge"));
        Assert.AreEqual("1", cartBadge.Text);

        _driver.FindElement(By.ClassName("shopping_cart_link")).Click();

        // Assert: Confirm the backpack is listed inside the cart
        IWebElement cartItemName = _driver.FindElement(By.ClassName("inventory_item_name"));
        Assert.AreEqual("Sauce Labs Backpack", cartItemName.Text);
    }

    // ==========================================
    // HELPER METHOD (Keeps tests clean and avoids duplicate code)
    // ==========================================
    private void LoginAs(string username, string password)
    {
        _driver.Navigate().GoToUrl(BaseUrl);
        _driver.FindElement(By.Id("user-name")).SendKeys(username);
        _driver.FindElement(By.Id("password")).SendKeys(password);
        _driver.FindElement(By.Id("login-button")).Click();
    }
}

