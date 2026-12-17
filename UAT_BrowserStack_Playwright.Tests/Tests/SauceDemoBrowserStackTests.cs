using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_BrowserStack_Playwright.Tests.Tests;

// ==========================================
// BROWSERSTACK AUTOMATE + PLAYWRIGHT POC TESTS
// ==========================================
// Demonstrates:
//   1. Running a Playwright test on BrowserStack Automate (default Windows 11 + Chrome)
//   2. Running a cross-browser matrix via [DataRow] (Chrome, Edge, macOS WebKit)
//   3. Auto-waiting web-first Expect assertions + automatic Passed/Failed reporting
//      in the BrowserStack Automate dashboard.
[TestClass]
public partial class SauceDemoBrowserStackTests : BrowserStackPlaywrightTestBase
{
    private const string SauceDemoUrl = "https://www.saucedemo.com/";

    [GeneratedRegex(".*inventory\\.html")]
    private static partial Regex InventoryUrlRegex();

    // 1. Basic Smoke Test on BrowserStack (uses default OS/browser or env var overrides)
    [TestMethod]
    [TestCategory("BrowserStack")]
    [TestCategory("Smoke")]
    public async Task SauceDemo_ValidLogin_LandsOnProductsPage()
    {
        IPage page = await CreateBrowserStackPageAsync();

        await page.GotoAsync(SauceDemoUrl);
        await page.GetByPlaceholder("Username").FillAsync("standard_user");
        await page.GetByPlaceholder("Password").FillAsync("secret_sauce");
        await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        await Expect(page).ToHaveURLAsync(InventoryUrlRegex());
        await Expect(page.Locator(".title")).ToHaveTextAsync("Products");
    }

    // 2. Cross-Browser Matrix on BrowserStack Automate
    // Runs the exact same Playwright flow across Windows Chrome, Windows Edge, and macOS WebKit.
    [TestMethod]
    [TestCategory("BrowserStack")]
    [TestCategory("CrossBrowser")]
    [DataRow("Windows", "11", "chrome", "latest")]
    [DataRow("Windows", "11", "edge", "latest")]
    [DataRow("OS X", "Sonoma", "playwright-webkit", "latest")]
    public async Task SauceDemo_CrossBrowser_LoginAndAddBackpackToCart(
        string os,
        string osVersion,
        string browser,
        string browserVersion)
    {
        IPage page = await CreateBrowserStackPageAsync(os, osVersion, browser, browserVersion);

        await page.GotoAsync(SauceDemoUrl);
        await page.GetByPlaceholder("Username").FillAsync("standard_user");
        await page.GetByPlaceholder("Password").FillAsync("secret_sauce");
        await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        ILocator backpackCard = page.Locator(".inventory_item")
            .Filter(new() { HasText = "Sauce Labs Backpack" });
        await backpackCard.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();

        await Expect(page.Locator(".shopping_cart_badge")).ToHaveTextAsync("1");
    }

    // 3. Negative Login Verification on BrowserStack
    [TestMethod]
    [TestCategory("BrowserStack")]
    public async Task SauceDemo_InvalidLogin_DisplaysErrorBanner()
    {
        IPage page = await CreateBrowserStackPageAsync();

        await page.GotoAsync(SauceDemoUrl);
        await page.GetByPlaceholder("Username").FillAsync("locked_out_user");
        await page.GetByPlaceholder("Password").FillAsync("secret_sauce");
        await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        ILocator errorBanner = page.Locator("[data-test='error']");
        await Expect(errorBanner).ToBeVisibleAsync();
        await Expect(errorBanner).ToContainTextAsync("Sorry, this user has been locked out");
    }
}

