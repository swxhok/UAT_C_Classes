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
//   4. Safely marks tests Inconclusive if credentials are not set, so local/CI solution runs stay green.
public abstract class BrowserStackPlaywrightTestBase
{
    public TestContext TestContext { get; set; } = null!;

    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;

    /// <summary>
    /// Opens a remote Playwright browser session on BrowserStack Automate and returns a fresh IPage.
    /// Defaults can be overridden per-test (for cross-browser [DataRow] matrices) or via env vars.
    /// </summary>
    protected async Task<IPage> CreateBrowserStackPageAsync(
        string? os = null,
        string? osVersion = null,
        string? browser = null,
        string? browserVersion = null)
    {
        string? username = Environment.GetEnvironmentVariable("BROWSERSTACK_USERNAME");
        string? accessKey = Environment.GetEnvironmentVariable("BROWSERSTACK_ACCESS_KEY");

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(accessKey))
        {
            Assert.Inconclusive(
                "BrowserStack credentials not found. Set BROWSERSTACK_USERNAME and BROWSERSTACK_ACCESS_KEY " +
                "in your terminal before running this POC project (see UAT_BrowserStack_Playwright.Tests/README.md).");
        }

        string targetOs = os ?? Environment.GetEnvironmentVariable("BROWSERSTACK_OS") ?? "Windows";
        string targetOsVersion = osVersion ?? Environment.GetEnvironmentVariable("BROWSERSTACK_OS_VERSION") ?? "11";
        string targetBrowser = browser ?? Environment.GetEnvironmentVariable("BROWSERSTACK_BROWSER") ?? "chrome";
        string targetBrowserVersion = browserVersion ?? Environment.GetEnvironmentVariable("BROWSERSTACK_BROWSER_VERSION") ?? "latest";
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

        _playwright = await Playwright.CreateAsync();

        // BrowserStack's Playwright WebSocket endpoint is always connected via Chromium.ConnectAsync,
        // while the actual remote browser (chrome, edge, playwright-firefox, playwright-webkit)
        // is selected by the "browser" capability above.
        _browser = await _playwright.Chromium.ConnectAsync(wsEndpoint);
        _page = await _browser.NewPageAsync();

        return _page;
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
            if (_page is not null)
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

