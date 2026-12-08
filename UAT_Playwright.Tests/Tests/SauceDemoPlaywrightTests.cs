using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright.MSTest;
using UAT_Playwright.Tests.PageObjects;

namespace UAT_Playwright.Tests.Tests;

// ==========================================
// LESSON PLAYWRIGHT: BASICS + POM + AUTO-WAITING ASSERTIONS
// ==========================================
// Inheriting from 'PageTest' (provided by Microsoft.Playwright.MSTest) automatically:
//   1. Launches a browser and creates a fresh isolated 'Page' before every test
//   2. Closes and cleans up the page/browser after every test
//   3. Gives you 'Expect(...)' web-first assertions that automatically retry until true!
[TestClass]
public class SauceDemoPlaywrightTests : PageTest
{
    // 1. Positive Login: Navigate, Fill, Click, and web-first Expect assertions
    [TestMethod]
    [TestCategory("Playwright")]
    public async Task Login_WithValidCredentials_LandsOnProductsPage()
    {
        // Arrange
        LoginPage loginPage = new(Page);
        await loginPage.NavigateAsync();

        // Act
        await loginPage.LoginAsync("standard_user", "secret_sauce");

        // Assert (Expect automatically waits & retries until the URL and heading match!)
        ProductsPage productsPage = new(Page);
        await Expect(Page).ToHaveURLAsync(new Regex(".*inventory\\.html"));
        await Expect(productsPage.PageTitle).ToHaveTextAsync("Products");
    }

    // 2. Data-Driven Negative Logins + Dismissing Error Banner (auto-waiting ToBeHiddenAsync)
    [TestMethod]
    [TestCategory("Playwright")]
    [DataRow("standard_user", "wrong_password", "Username and password do not match")]
    [DataRow("locked_out_user", "secret_sauce", "Sorry, this user has been locked out")]
    [DataRow("", "secret_sauce", "Username is required")]
    public async Task Login_WithInvalidCredentials_ShowsAndDismissesError(
        string username,
        string password,
        string expectedErrorPart)
    {
        // Arrange
        LoginPage loginPage = new(Page);
        await loginPage.NavigateAsync();

        // Act
        await loginPage.LoginAsync(username, password);

        // Assert error banner is visible and contains the expected message
        await Expect(loginPage.ErrorBanner).ToBeVisibleAsync();
        await Expect(loginPage.ErrorBanner).ToContainTextAsync(expectedErrorPart);

        // Dismiss error and verify it disappears (no manual Explicit Wait needed!)
        await loginPage.DismissErrorAsync();
        await Expect(loginPage.ErrorBanner).ToBeHiddenAsync();
    }

    // 3. Multi-Page Shopping Flow: Add item, check badge, open cart, remove item
    [TestMethod]
    [TestCategory("Playwright")]
    public async Task AddAndRemoveBackpack_UpdatesCartBadgeAndCartContents()
    {
        // Arrange
        LoginPage loginPage = new(Page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");

        ProductsPage productsPage = new(Page);

        // Act: Add backpack to cart and verify badge
        await productsPage.AddProductToCartAsync("Sauce Labs Backpack");
        await Expect(productsPage.CartBadge).ToHaveTextAsync("1");

        // Open cart and verify item appears
        CartPage cartPage = await productsPage.OpenCartAsync();
        await Expect(cartPage.PageTitle).ToHaveTextAsync("Your Cart");
        await Expect(cartPage.GetCartItemByName("Sauce Labs Backpack")).ToBeVisibleAsync();

        // Remove backpack and verify both item and badge disappear
        await cartPage.RemoveProductAsync("Sauce Labs Backpack");
        await Expect(cartPage.GetCartItemByName("Sauce Labs Backpack")).ToBeHiddenAsync();
        await Expect(cartPage.CartBadge).ToBeHiddenAsync();
    }

    // 4. Dropdown Sorting (built-in SelectOptionAsync)
    [TestMethod]
    [TestCategory("Playwright")]
    public async Task SortProducts_NameZToA_PlacesTestAllTheThingsShirtFirst()
    {
        // Arrange
        LoginPage loginPage = new(Page);
        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");

        ProductsPage productsPage = new(Page);

        // Act
        await productsPage.SortByValueAsync("za");

        // Assert
        await Expect(productsPage.FirstProductName).ToHaveTextAsync("Test.allTheThings() T-Shirt (Red)");
    }
}

