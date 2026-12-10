# C# & Automation Testing Study Guide (`UAT_C_Classes`)

A quick-reference study guide covering every lesson project in [UAT_C_First_Class.slnx](./UAT_C_First_Class.slnx) — from C# fundamentals through MSTest, Selenium 4 (POM, XPaths, Waits), Playwright, and Antigravity Skills.

---

## 1. Solution Map

| Lesson / Project | Type | Topics Covered |
| --- | --- | --- |
| `UAT_C_First_Class.csproj` (`UAT_1st_2nd_3rd.cs`) | Console App | Variables, data types (`int`, `double`, `decimal`, `string`, `bool`, `var`), operators, `if`/`else`, `switch`, loops (`for`, `foreach`, `while`, `do-while`, `break`, `continue`). |
| `UAT_4th_Class` (`UAT_4th_Class.cs`) | Console App | Fixed-size 1D & 2D arrays (`Length`, `Array.Sort`) and dynamic `List<T>` (`Add`, `Insert`, `Contains`, `IndexOf`, `Remove`, `RemoveAt`). |
| `UAT_ForEach_Class` (`UAT_ForEach_Class.cs`) | Console App | `foreach` loops over arrays, `List<T>`, `string` characters, 2D arrays, and `continue`/`break`. |
| `UAT_5th_Class` (`UAT_5th_Class.cs`) | Console App | `Console.ReadLine()`, parsing (`int.Parse`, `bool.Parse`, `double.Parse`, `decimal.Parse`), breakpoints, and `try`/`catch` (`FormatException`). |
| `UAT_6th_Class` (`UAT_6th_Class.cs`, `Customer.cs`, `Address.cs`, `SavingsAccount.cs`) | Console App | **Methods, Classes & Objects**: constructors & chaining (`: this(...)`), auto-implemented & read-only (`=>`) properties, `public` vs `private`, composition (`Customer` has an `Address?` and `List<SavingsAccount>`), null safety (`?.` / `??`). |
| `UAT_7th_Class` (`UAT_7th_Class.cs`, `Calculator.cs`) | Console App | **Calculator Console App**: `Calculator` class (`Add`, `Minus`, `Multiply`, `Divide`, `Power` via `Math.Pow`), `double` support, `CultureInfo.InvariantCulture` parsing, `try`/`catch` validation, `DivideByZeroException`, repeat loop. |
| `UAT_7th_Class.Tests` (`CalculatorTests.cs`) | MSTest | **Unit Testing with MSTest**: Arrange-Act-Assert, `[TestClass]`, `[TestMethod]`, `[DataRow]`, `[TestCategory]`, `[TestInitialize]`, `[TestCleanup]`, `Assert.AreEqual`, `Assert.ThrowsExactly<DivideByZeroException>`. |
| `UAT_9th_Class.SeleniumTests` (`CustomerPortalTests.cs`) | Selenium + MSTest | **Selenium Basics**: `IWebDriver`, `ChromeDriver`, `IWebElement`, `Navigate().GoToUrl()`, `By.Id`, `By.Name`, `By.TagName`, `SendKeys()`, `Click()`, `.Text`, `ImplicitWait`, `Quit()`/`Dispose()`. |
| `UAT_SeleniumDemo.Tests` (`SauceDemoTests.cs`) | Selenium + MSTest | **Runnable Selenium Demo** against `https://www.saucedemo.com/`: positive & data-driven negative logins, cart flow, helper methods (`LoginAs`). |
| `UAT_10th_Class.PomTests` (`PageObjects/`, `Tests/`) | Selenium + POM | **Page Object Model**: separating locators & browser actions (Page Objects) from assertions (Test Classes), sub-Page Object components (`HeaderComponent`), `SelectElement` dropdown sorting. |
| `UAT_11th_Class.WaitsAndXPathTests` (`Helpers/`, `PageObjects/`, `Tests/`) | Selenium + POM | **Relative XPaths & Waits**: `text()`, `contains()`, `@id`, `@name`, `*`, child `/`, parent `/..`, `ImplicitWait`, **Explicit Waits** (`WebDriverWait` + `ExpectedConditions`), `[DoNotParallelize]`. |
| `UAT_Playwright.Tests` (`PageObjects/`, `Tests/`) | Playwright + MSTest v4 | **Playwright Basics**: `Microsoft.Playwright.MSTest.v4`, `PageTest` (auto setup/teardown), `async`/`await`, user-facing `ILocator`s (`GetByRole`, `GetByPlaceholder`, `.Filter()`), auto-waiting, web-first `Expect(...)` assertions. |
| `UAT_BrowserStack_Playwright.Tests` (`BrowserStackPlaywrightTestBase.cs`, `Tests/`) | Playwright + BrowserStack | **Cloud & Local Fallback Playwright**: connects to BrowserStack Automate via WebSocket (`wss://cdp.browserstack.com/playwright?caps=...`), cross-browser `[DataRow]` matrix (Chrome, Edge, WebKit), automatic local Playwright fallback when credentials aren't set. |
| `UAT_Percy.VisualTests` (`.percy.yml`, `PageObjects/`, `Tests/`) | Playwright + Percy | **Visual Regression Testing (BrowserStack Percy)**: `PercyIO.Playwright`, full-page & interactive state snapshots, responsive `widths`, `scope` component snapshots, `percyCSS` dynamic masking, and `SIMULATE_VISUAL_CHANGE` diff simulator. |
| `UAT_BrowserStack_Playwright.Tests` (`BrowserStackPlaywrightTestBase.cs`, `Tests/`) | Playwright + BrowserStack Automate | **BrowserStack Automate POC**: remote Playwright via `wss://cdp.browserstack.com/playwright`, env-var credentials, `[DataRow]` cross-browser matrix (Chrome, Edge, macOS WebKit), `browserstack_executor` pass/fail status reporting, `Workers = 2` parallel cap. |

---

## 2. Key Concepts Quick Reference

### MSTest Lifecycle & Attributes
MSTest calls lifecycle hooks **automatically** around every `[TestMethod]` (and every `[DataRow]`):
1. **`[TestInitialize]`** — Runs **before** each test (fresh object or fresh browser).
2. **`[TestMethod]`** — Runs **Arrange → Act → Assert**.
3. **`[TestCleanup]`** — Runs **after** each test, even if the test fails (closes browser with `Quit()`).

Other useful attributes: `[DataRow(...)]` (data-driven tests), `[TestCategory("...")]` (filtering), `[Ignore("reason")]` (skip test), `[DoNotParallelize]` (prevents headed Chrome windows from stealing focus).

### Page Object Model (POM) Golden Rules
- **Page Objects** own the URL, `private` locators, and action/query methods (`Login(...)`, `AddProductToCart(...)`, `PageTitleText`).
- **Test Classes** own `_webDriver` setup/teardown and **all `Assert` / `Expect` checks**.
- Reusable UI sections (like a navigation/cart header) can be their own **sub-Page Object** (`HeaderComponent`) exposed as a property on parent pages.

### Relative XPaths (`//...`)
Avoid brittle absolute XPaths (`/html/body/div[1]/...`). Prefer relative XPaths:
- Exact text: `//h1[text()="Welcome to Skipton Online"]`
- Partial text: `//h1[contains(text(),"Welcome to")]`
- By attribute: `//input[@id="loginId"]`, `//input[@name="LoginId"]`, `//*[@data-test="username"]`
- Child (`/`): `//a[@class="shopping_cart_link"]/span[contains(@class,"shopping_cart_badge")]`
- Parent (`/..`): `//div[text()="Sauce Labs Backpack"]/../../..//button[contains(text(),"Add to cart")]`

### Selenium Waits
- **Implicit Wait:** Global `FindElement` timeout (`_webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);`). Only checks DOM existence.
- **Explicit Wait (`WebDriverWait`):** Polls a specific condition until met or timed out (`ElementIsVisible`, `ElementToBeClickable`, `TextToBePresentInElementLocated`, `InvisibilityOfElementLocated`).
- *Note for Selenium 4.54+ on .NET 10:* Avoid legacy `DotNetSeleniumExtras.WaitHelpers` (targets Selenium 3); use `WebDriverWait.Until(driver => ...)` or a local `Helpers/ExpectedConditions.cs`.

### Playwright vs. Selenium Highlights
- **NuGet package for .NET 10 / MSTest 4:** Install **`Microsoft.Playwright.MSTest.v4`** (not the older `Microsoft.Playwright.MSTest`).
- **Automatic lifecycle:** Inherit from `PageTest`—no manual browser startup/shutdown code needed.
- **Auto-waiting:** Actions (`FillAsync`, `ClickAsync`, `SelectOptionAsync`) and `await Expect(...).ToHaveTextAsync(...)` / `ToBeVisibleAsync()` / `ToBeHiddenAsync()` automatically retry until ready.
- **Resilient locators:** `GetByRole`, `GetByPlaceholder`, `.Filter(new() { HasText = ... })` avoid fragile parent XPaths and `StaleElementReferenceException`.

---

## 3. Useful CLI Commands

```powershell
# Build the entire solution
dotnet build UAT_C_First_Class.slnx

# Run Calculator unit tests
dotnet test UAT_7th_Class.Tests\UAT_7th_Class.Tests.csproj

# Run Lesson 10 & 11 Selenium SauceDemo tests
dotnet test UAT_10th_Class.PomTests\UAT_10th_Class.PomTests.csproj --filter TestCategory=POM
dotnet test UAT_11th_Class.WaitsAndXPathTests\UAT_11th_Class.WaitsAndXPathTests.csproj --filter TestCategory=WaitsAndXPath

# Run Playwright tests (headless / fast)
dotnet test UAT_Playwright.Tests\UAT_Playwright.Tests.csproj

# Run Playwright tests headed (watch browser) or in slow motion (500 ms)
$env:HEADED="1"; dotnet test UAT_Playwright.Tests\UAT_Playwright.Tests.csproj
dotnet test UAT_Playwright.Tests\UAT_Playwright.Tests.csproj -- Playwright.LaunchOptions.Headless=false Playwright.LaunchOptions.SlowMo=500

# Record new Playwright C# steps with Codegen
pwsh UAT_Playwright.Tests\bin\Debug\net10.0\playwright.ps1 codegen https://www.saucedemo.com/

# Run BrowserStack Automate Playwright POC (set credentials in current PowerShell session first)
$env:BROWSERSTACK_USERNAME="your_username"; $env:BROWSERSTACK_ACCESS_KEY="your_access_key"
dotnet test UAT_BrowserStack_Playwright.Tests\UAT_BrowserStack_Playwright.Tests.csproj --filter TestCategory=Smoke
dotnet test UAT_BrowserStack_Playwright.Tests\UAT_BrowserStack_Playwright.Tests.csproj
```

---

## 4. Antigravity Workspace Skills (`.agents/skills/`)
This repo includes three custom learning skills that activate automatically in future chats:
- `csharp-automation-tutor` — `.NET 10` / MSTest conventions & beginner-friendly explanations.
- `selenium-pom-guide` — Selenium 4, POM, Explicit Waits & XPath cheatsheet.
- `playwright-mstest-guide` — Playwright + MSTest v4 setup, commands & Selenium comparison.

