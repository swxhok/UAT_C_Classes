using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_BrowserStack_Playwright.Tests;

// ==========================================
// BROWSERSTACK AUTOMATE + PLAYWRIGHT BASE CLASS (POC)
// ==========================================
// Connects Playwright directly to BrowserStack Automate's WebSocket endpoint:
//   wss://cdp.browserstack.com/playwright?caps=<url-encoded-json>
//
// Why this pattern?
//   1. Zero extra NuGet adapters — uses built-in System.Text.Json + Microsoft.Playwright.
//   2. Credentials are read ONLY from environment variables (never committed to Git).
//   3. Automatically marks each BrowserStack session as Passed/Failed in [TestCleanup].
//   4. Automatically falls back to a local Playwright browser when BrowserStack credentials are not set,
//      so all tests stay runnable even without an active Automate license.
public abstract class BrowserStackPlaywrightTestBase
{
    public TestContext TestContext { get; set; } = null!;

    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;
    private bool _isBrowserStackSession;

    /// <summary>
    /// Opens a remote Playwright browser session on BrowserStack Automate and returns a fresh IPage.
    /// If BROWSERSTACK_USERNAME / BROWSERSTACK_ACCESS_KEY are not set (or BROWSERSTACK_LOCAL_FALLBACK=true),
    /// automatically falls back to a local Playwright browser.
    /// </summary>
    protected async Task<IPage> CreateBrowserStackPageAsync(
        string? os = null,
        string? osVersion = null,
        string? browser = null,
        string? browserVersion = null)
    {
        string? username = Environment.GetEnvironmentVariable("BROWSERSTACK_USERNAME");
        string? accessKey = Environment.GetEnvironmentVariable("BROWSERSTACK_ACCESS_KEY");
        bool forceLocal = string.Equals(
            Environment.GetEnvironmentVariable("BROWSERSTACK_LOCAL_FALLBACK"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        string targetOs = os ?? Environment.GetEnvironmentVariable("BROWSERSTACK_OS") ?? "Windows";
        string targetOsVersion = osVersion ?? Environment.GetEnvironmentVariable("BROWSERSTACK_OS_VERSION") ?? "11";
        string targetBrowser = browser ?? Environment.GetEnvironmentVariable("BROWSERSTACK_BROWSER") ?? "chrome";
        string targetBrowserVersion = browserVersion ?? Environment.GetEnvironmentVariable("BROWSERSTACK_BROWSER_VERSION") ?? "latest";

        _playwright = await Playwright.CreateAsync();

        if (forceLocal || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(accessKey))
        {
            _isBrowserStackSession = false;
            _browser = await LaunchLocalFallbackBrowserAsync(_playwright, targetBrowser);
            _page = await _browser.NewPageAsync();
            return _page;
        }

        _isBrowserStackSession = true;
        string buildName = Environment.GetEnvironmentVariable("BROWSERSTACK_BUILD") ?? "UAT-Playwright-POC";
        string projectName = Environment.GetEnvironmentVariable("BROWSERSTACK_PROJECT") ?? "UAT_C_First_Class";

        Version? pwAssemblyVersion = typeof(IPlaywright).Assembly.GetName().Version;
        string playwrightVersion =
            Environment.GetEnvironmentVariable("BROWSERSTACK_PLAYWRIGHT_VERSION")
            ?? (pwAssemblyVersion is not null
                ? $"{pwAssemblyVersion.Major}.{pwAssemblyVersion.Minor}.{pwAssemblyVersion.Build}"
                : "1.50.0");

        Dictionary<string, object> capabilities = new()
        {
            ["browser"] = targetBrowser,
            ["browser_version"] = targetBrowserVersion,
            ["os"] = targetOs,
            ["os_version"] = targetOsVersion,
            ["name"] = $"{TestContext.TestName} ({targetOs} {targetOsVersion} - {targetBrowser})",
            ["build"] = buildName,
            ["project"] = projectName,
            ["browserstack.username"] = username,
            ["browserstack.accessKey"] = accessKey,
            ["client.playwrightVersion"] = playwrightVersion,
            ["browserstack.debug"] = "true",
            ["browserstack.console"] = "errors",
            ["browserstack.networkLogs"] = "true"
        };

        string capsJson = JsonSerializer.Serialize(capabilities);
        string wsEndpoint = $"wss://cdp.browserstack.com/playwright?caps={Uri.EscapeDataString(capsJson)}";

        TestContext.WriteLine($"Running on BrowserStack Automate: {targetOs} {targetOsVersion} / {targetBrowser} {targetBrowserVersion}");

        // BrowserStack's Playwright WebSocket endpoint is always connected via Chromium.ConnectAsync,
        // while the actual remote browser (chrome, edge, playwright-firefox, playwright-webkit)
        // is selected by the "browser" capability above.
        _browser = await _playwright.Chromium.ConnectAsync(wsEndpoint);
        _page = await _browser.NewPageAsync();

        return _page;
    }

    private async Task<IBrowser> LaunchLocalFallbackBrowserAsync(IPlaywright playwright, string targetBrowser)
    {
        bool headless = Environment.GetEnvironmentVariable("HEADED") != "1";
        string normalized = targetBrowser.Trim().ToLowerInvariant();

        TestContext.WriteLine(
            $"BrowserStack credentials not set — running local Playwright fallback ({normalized}, Headless={headless}).");

        return normalized switch
        {
            "edge" or "msedge" => await playwright.Chromium.LaunchAsync(new()
            {
                Channel = "msedge",
                Headless = headless
            }),
            "firefox" or "playwright-firefox" => await playwright.Firefox.LaunchAsync(new()
            {
                Headless = headless
            }),
            "webkit" or "playwright-webkit" => await playwright.Webkit.LaunchAsync(new()
            {
                Headless = headless
            }),
            _ => await playwright.Chromium.LaunchAsync(new()
            {
                Headless = headless
            })
        };
    }

    /// <summary>
    /// Helper wrappers matching Microsoft.Playwright.MSTest.PageTest so tests read identically.
    /// </summary>
    protected static IPageAssertions Expect(IPage page) => Assertions.Expect(page);
    protected static ILocatorAssertions Expect(ILocator locator) => Assertions.Expect(locator);

    [TestCleanup]
    public async Task BrowserStackCleanupAsync()
    {
        try
        {
            if (_isBrowserStackSession && _page is not null)
            {
                bool passed = TestContext.CurrentTestOutcome == UnitTestOutcome.Passed;
                var statusPayload = new
                {
                    action = "setSessionStatus",
                    arguments = new
                    {
                        status = passed ? "passed" : "failed",
                        reason = passed
                            ? "Test passed in MSTest."
                            : $"Test ended with outcome: {TestContext.CurrentTestOutcome}"
                    }
                };

                try
                {
                    await _page.EvaluateAsync(
                        "(_ => {})",
                        $"browserstack_executor: {JsonSerializer.Serialize(statusPayload)}");
                }
                catch
                {
                    // Ignore status-reporting errors if the remote page/session already closed.
                }
            }
        }
        finally
        {
            if (_browser is not null)
            {
                await _browser.CloseAsync();
            }

            _playwright?.Dispose();
        }
    }
}

