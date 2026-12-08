using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_Playwright.Tests.PageObjects;

// ==========================================
// PLAYWRIGHT PAGE OBJECT 1: LOGIN PAGE
// ==========================================
// Compare with Selenium:
//   - Uses IPage instead of IWebDriver
//   - Uses ILocator instead of IWebElement (locators auto-wait & never throw StaleElementReferenceException!)
//   - Uses user-facing locators like GetByPlaceholder(...) and GetByRole(...)
public class LoginPage
{
    private readonly IPage _page;

    public string Url => "https://www.saucedemo.com/";

    // Locators (lazy — Playwright only queries the page when you act or assert on them)
    public ILocator UsernameInput => _page.GetByPlaceholder("Username");
    public ILocator PasswordInput => _page.GetByPlaceholder("Password");
    public ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    public ILocator ErrorBanner => _page.Locator("[data-test='error']");
    public ILocator DismissErrorButton => _page.Locator(".error-button");

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(Url);
    }

    // FillAsync automatically clears the input and waits until it is visible & editable!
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
}

