---
name: playwright-mstest-guide
description: >-
  Guides Playwright browser testing with C# and MSTest v4 (.NET 10), including
  PageTest, user-facing locators, web-first Expect assertions, and Page Object
  Models. Use when creating, running, debugging, or comparing Playwright tests.
---

# Playwright & MSTest v4 Skill

## Setup & Required Packages (.NET 10)
1. Install **`Microsoft.Playwright.MSTest.v4`** (required for MSTest 4.x—do **not** use the legacy `Microsoft.Playwright.MSTest` package with MSTest 4, or test discovery will report 0 tests).
2. After building the project, install Playwright's bundled browser(s) once:
   ```powershell
   pwsh <Project>\bin\Debug\net10.0\playwright.ps1 install chromium
   ```

## Writing Playwright Tests
1. Inherit test classes from `PageTest` (`Microsoft.Playwright.MSTest`) for automatic per-test browser/context/page lifecycle—no manual `[TestInitialize]`/`[TestCleanup]` browser code needed.
2. Mark test methods `public async Task` and `await` every Playwright call.
3. In Page Objects, pass `IPage` into the constructor and expose lazy `ILocator` properties using user-facing locators (`GetByRole`, `GetByPlaceholder`, `GetByText`, `.Filter(new() { HasText = ... })`).
4. Rely on Playwright's built-in **auto-waiting** (`FillAsync`, `ClickAsync`, `SelectOptionAsync`) and **web-first assertions** (`await Expect(locator).ToHaveTextAsync(...)`, `ToBeVisibleAsync()`, `ToBeHiddenAsync()`, `ToHaveURLAsync(...)`).
5. For comparisons with Selenium, see [Playwright vs. Selenium Reference](./references/playwright-vs-selenium.md).

## Useful Commands
- **Headless (default / fast):** `dotnet test <Project>\<Project>.csproj`
- **Headed (watch browser live):** `$env:HEADED="1"; dotnet test <Project>\<Project>.csproj`
- **Slow motion (500 ms):** `dotnet test <Project>\<Project>.csproj -- Playwright.LaunchOptions.Headless=false Playwright.LaunchOptions.SlowMo=500`
- **Codegen recorder:** `pwsh <Project>\bin\Debug\net10.0\playwright.ps1 codegen <url>`

## Keeping Study Notes Up to Date
- Whenever a new Playwright lesson project, locator/assertion pattern, or workflow is added, automatically update `LEARNING_NOTES.md` (Solution Map, key concepts, and CLI commands) and update [playwright-vs-selenium.md](./references/playwright-vs-selenium.md) when new comparisons apply.

