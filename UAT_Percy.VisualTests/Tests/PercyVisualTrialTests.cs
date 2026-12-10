using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright.MSTest;
using UAT_Percy.VisualTests.Helpers;
using UAT_Percy.VisualTests.PageObjects;

namespace UAT_Percy.VisualTests.Tests;

// ==========================================
// BROWSERSTACK PERCY VISUAL TESTING TRIAL SUITE
// ==========================================
// Run with Percy CLI:
//   $env:PERCY_TOKEN = "web_your_token_here"
//   npx --yes @percy/cli exec --config UAT_Percy.VisualTests\.percy.yml -- dotnet test UAT_Percy.VisualTests\UAT_Percy.VisualTests.csproj
//
// Run normally without Percy CLI (snapshots gracefully no-op while functional tests still pass):
//   dotnet test UAT_Percy.VisualTests\UAT_Percy.VisualTests.csproj
[TestClass]
public class PercyVisualTrialTests : PageTest
{
    // 1. BASIC FULL-PAGE SNAPSHOT (uses global widths & CSS from .percy.yml)
    [TestMethod]
    [TestCategory("Percy")]
    [TestCategory("Baseline")]
    public async Task LoginPage_DefaultFullPageSnapshot()
    {
        // Arrange
        SauceDemoStorePage store = new(Page);
        await store.NavigateToLoginAsync();
        await Expect(store.LoginButton).ToBeVisibleAsync();

        // Optional: injects a visual CSS bug when SIMULATE_VISUAL_CHANGE=true
        await store.InjectLoginVisualBugIfEnabledAsync();

        // Act & Visual Assert: Captures DOM snapshot using .percy.yml defaults (375px, 768px, 1280px)
        await PercySnapshotHelper.SnapshotAsync(Page, "01 - Login Page (Default)");
    }

    // 2. INTERACTIVE UI STATES (Error Banner Visible vs. Dismissed)
    [TestMethod]
    [TestCategory("Percy")]
    public async Task LoginPage_InteractiveErrorAndDismissedStates()
    {
        // Arrange
        SauceDemoStorePage store = new(Page);
        await store.NavigateToLoginAsync();

        // Act: Trigger locked-out error state
        await store.LoginAsync("locked_out_user", "secret_sauce");
        await Expect(store.ErrorBanner).ToBeVisibleAsync();

        // Capture visual state WITH the error banner displayed
        await PercySnapshotHelper.SnapshotAsync(Page, "02a - Login Page (Locked-Out Error State)");

        // Dismiss the error banner and capture the clean state
        await store.DismissErrorAsync();
        await Expect(store.ErrorBanner).ToBeHiddenAsync();

        await PercySnapshotHelper.SnapshotAsync(Page, "02b - Login Page (Error Dismissed)");
    }

    // 3. CUSTOM RESPONSIVE WIDTHS + SCOPED COMPONENT SNAPSHOT
    [TestMethod]
    [TestCategory("Percy")]
    public async Task ProductsPage_ResponsiveWidthsAndScopedComponent()
    {
        // Arrange
        SauceDemoStorePage store = new(Page);
        await store.NavigateToLoginAsync();
        await store.LoginAsync("standard_user", "secret_sauce");
        await Expect(store.PageTitle).ToHaveTextAsync("Products");

        await store.InjectProductsVisualBugIfEnabledAsync();

        // A) Per-snapshot responsive widths override (mobile, tablet, desktop)
        Dictionary<string, object> responsiveOptions = new()
        {
            ["widths"] = new[] { 375, 768, 1280 },
            ["minHeight"] = 1024
        };
        await PercySnapshotHelper.SnapshotAsync(Page, "03a - Products Page (Responsive Widths)", responsiveOptions);

        // B) Scoped snapshot: captures ONLY the product grid component, ignoring header/footer
        Dictionary<string, object> scopedOptions = new()
        {
            ["scope"] = ".inventory_list",
            ["widths"] = new[] { 1280 }
        };
        await PercySnapshotHelper.SnapshotAsync(Page, "03b - Products Grid (Scoped Component)", scopedOptions);
    }

    // 4. MASKING DYNAMIC DATA WITH percyCSS (Prevents False-Positive Diffs)
    [TestMethod]
    [TestCategory("Percy")]
    public async Task ProductsPage_DynamicContentMaskingWithPercyCss()
    {
        // Arrange
        SauceDemoStorePage store = new(Page);
        await store.NavigateToLoginAsync();
        await store.LoginAsync("standard_user", "secret_sauce");
        await Expect(store.PageTitle).ToHaveTextAsync("Products");

        // Even if SIMULATE_VISUAL_CHANGE=true modifies the price to "$999.99",
        // percyCSS hides .inventory_item_price so Percy treats this snapshot as unchanged!
        await store.InjectProductsVisualBugIfEnabledAsync();

        Dictionary<string, object> maskedOptions = new()
        {
            ["widths"] = new[] { 1280 },
            ["percyCSS"] = ".inventory_item_price { visibility: hidden !important; }"
        };

        await PercySnapshotHelper.SnapshotAsync(Page, "04 - Products Page (Prices Masked via percyCSS)", maskedOptions);
    }

    // 5. MULTI-STEP E-COMMERCE VISUAL JOURNEY (Products -> Cart -> Checkout)
    [TestMethod]
    [TestCategory("Percy")]
    public async Task CartAndCheckoutFlow_MultiStepVisualJourney()
    {
        // Arrange
        SauceDemoStorePage store = new(Page);
        await store.NavigateToLoginAsync();
        await store.LoginAsync("standard_user", "secret_sauce");
        await Expect(store.PageTitle).ToHaveTextAsync("Products");

        // Step 1: Add backpack and capture Cart Badge state
        await store.AddProductToCartAsync("Sauce Labs Backpack");
        await Expect(store.CartBadge).ToHaveTextAsync("1");
        await PercySnapshotHelper.SnapshotAsync(Page, "05a - Products Page (1 Item in Cart)");

        // Step 2: Open Cart page and capture snapshot
        await store.OpenCartAsync();
        await Expect(store.PageTitle).ToHaveTextAsync("Your Cart");
        await PercySnapshotHelper.SnapshotAsync(Page, "05b - Shopping Cart Page");

        // Step 3: Proceed to Checkout step 1 and capture snapshot
        await store.ClickCheckoutAsync();
        await Expect(store.PageTitle).ToHaveTextAsync("Checkout: Your Information");
        await PercySnapshotHelper.SnapshotAsync(Page, "05c - Checkout Info Page");
    }
}

