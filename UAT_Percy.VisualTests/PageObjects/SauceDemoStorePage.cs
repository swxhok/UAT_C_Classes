using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_Percy.VisualTests.PageObjects;

// ==========================================
// PAGE OBJECT FOR PERCY VISUAL TESTING TRIAL (SauceDemo)
// ==========================================
public class SauceDemoStorePage
{
    private readonly IPage _page;

    public string BaseUrl => "https://www.saucedemo.com/";

    public ILocator UsernameInput => _page.GetByPlaceholder("Username");
    public ILocator PasswordInput => _page.GetByPlaceholder("Password");
    public ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    public ILocator ErrorBanner => _page.Locator("[data-test='error']");
    public ILocator DismissErrorButton => _page.Locator(".error-button");
    public ILocator PageTitle => _page.Locator(".title");
    public ILocator CartBadge => _page.Locator(".shopping_cart_badge");
    public ILocator CartLink => _page.Locator(".shopping_cart_link");
    public ILocator CheckoutButton => _page.GetByRole(AriaRole.Button, new() { Name = "Checkout" });

    // Set $env:SIMULATE_VISUAL_CHANGE = "true" in PowerShell to inject intentional UI regressions
    // so you can test Percy's visual diff viewer, side-by-side comparison, and approval workflow.
    public static bool SimulateVisualChange =>
        string.Equals(
            Environment.GetEnvironmentVariable("SIMULATE_VISUAL_CHANGE"),
            "true",
            StringComparison.OrdinalIgnoreCase);

    public SauceDemoStorePage(IPage page)
    {
        _page = page;
    }

    public async Task NavigateToLoginAsync()
    {
        await _page.GotoAsync(BaseUrl);
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task DismissErrorAsync()
    {
        await DismissErrorButton.ClickAsync();
    }

    public async Task AddProductToCartAsync(string productName)
    {
        ILocator card = _page.Locator(".inventory_item").Filter(new() { HasText = productName });
        await card.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();
    }

    public async Task OpenCartAsync()
    {
        await CartLink.ClickAsync();
    }

    public async Task ClickCheckoutAsync()
    {
        await CheckoutButton.ClickAsync();
    }

    // Injects subtle, realistic CSS/UI regressions (only when SIMULATE_VISUAL_CHANGE=true)
    // Notice: Functional assertions STILL PASS — only visual testing (Percy) catches these!
    public async Task InjectLoginVisualBugIfEnabledAsync()
    {
        if (!SimulateVisualChange)
        {
            return;
        }

        await _page.EvaluateAsync(@"() => {
            const btn = document.getElementById('login-button');
            if (btn) {
                btn.style.backgroundColor = '#d9534f';
                btn.style.borderRadius = '24px';
            }
            const logo = document.querySelector('.login_logo');
            if (logo) {
                logo.style.letterSpacing = '6px';
            }
        }");
    }

    public async Task InjectProductsVisualBugIfEnabledAsync()
    {
        if (!SimulateVisualChange)
        {
            return;
        }

        await _page.EvaluateAsync(@"() => {
            const firstPrice = document.querySelector('.inventory_item_price');
            if (firstPrice) {
                firstPrice.textContent = '$999.99';
                firstPrice.style.color = '#d9534f';
            }
        }");
    }
}

