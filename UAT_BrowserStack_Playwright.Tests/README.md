# BrowserStack Automate + Playwright Proof of Concept

This is an isolated MSTest v4 (.NET 10) project that connects Playwright tests directly to **BrowserStack Automate** without modifying any of your existing local Selenium or Playwright projects.

> **Local Fallback Mode:** If `BROWSERSTACK_USERNAME` / `BROWSERSTACK_ACCESS_KEY` are **not** set (or if `$env:BROWSERSTACK_LOCAL_FALLBACK = "true"`), tests automatically run locally using Playwright's bundled Chromium, Edge (`msedge`), Firefox, or WebKit browsers—so you can run the full suite even without an active Automate license.

## 1. Set Your BrowserStack Credentials (PowerShell)

Find your **Username** and **Access Key** in BrowserStack under **Account (top-right) -> Access Key**, then set them in your current PowerShell terminal session (never commit credentials to Git):

```powershell
$env:BROWSERSTACK_USERNAME = "your_username_here"
$env:BROWSERSTACK_ACCESS_KEY = "your_access_key_here"
```

## 2. Run the Proof of Concept

Run just the single smoke test first (uses 1 BrowserStack Automate parallel thread):

```powershell
dotnet test UAT_BrowserStack_Playwright.Tests\UAT_BrowserStack_Playwright.Tests.csproj --filter "TestCategory=Smoke"
```

Run the full cross-browser POC (Windows Chrome, Windows Edge, and macOS WebKit — capped at 2 parallel workers in `MSTestSettings.cs` to stay well inside your 5-thread pool):

```powershell
dotnet test UAT_BrowserStack_Playwright.Tests\UAT_BrowserStack_Playwright.Tests.csproj
```

## 3. Optional Environment Variable Overrides

You can override the default browser/OS/build name without editing code:

```powershell
$env:BROWSERSTACK_OS = "OS X"
$env:BROWSERSTACK_OS_VERSION = "Sonoma"
$env:BROWSERSTACK_BROWSER = "playwright-firefox"
$env:BROWSERSTACK_BUILD = "My-First-POC-Run"
```

## 4. View Results

Open [automate.browserstack.com](https://automate.browserstack.com) and look for project **`UAT_C_First_Class`** -> build **`UAT-Playwright-POC`**. Each test records video, console errors, network logs, and Passed/Failed status automatically.

