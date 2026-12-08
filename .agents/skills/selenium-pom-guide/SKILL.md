---
name: selenium-pom-guide
description: >-
  Guides Selenium 4 WebDriver testing with C#, MSTest, Page Object Models,
  relative XPaths, and Explicit Waits. Use when creating, debugging, or
  explaining Selenium browser tests or Page Objects.
---

# Selenium 4 & Page Object Model Skill

## Required Packages
- `Selenium.WebDriver` (includes Selenium Manager for automatic browser drivers)
- `Selenium.Support` (provides `WebDriverWait` and `SelectElement`)
- Do **not** install legacy `DotNetSeleniumExtras.WaitHelpers` or `SeleniumExtras.WaitHelpers` with `Selenium.WebDriver` 4.54+ (they target older `WebDriver` assemblies and cause `CS0012`). Instead, use `WebDriverWait.Until(driver => ...)` or a local `Helpers/ExpectedConditions.cs` predicate class.

## Page Object Model Rules
1. Pass `IWebDriver` into each Page Object's constructor; keep browser creation in `[TestInitialize]` and `Quit()` + `Dispose()` in `[TestCleanup]`.
2. Keep all `By.*` locators `private` inside Page Objects—never expose raw locators or `IWebElement` lookups in Test Classes.
3. Split large or shared UI sections (e.g., navigation/cart headers) into reusable sub-Page Object components exposed as properties on parent pages.
4. Keep assertions inside Test Classes, not Page Objects.

## Locators, Waits & Reliability
- Prefer `By.Id`, `By.CssSelector`, or **relative XPaths** (`//...`); avoid brittle absolute XPaths (`/html/body/...`). See [XPath Cheatsheet](./references/xpath-cheatsheet.md).
- Prefer **Explicit Waits** (`WebDriverWait`) inside Page Objects over long `ImplicitWait` timeouts, and never use `Thread.Sleep`.
- Add `[DoNotParallelize]` on headed Selenium UI test classes so simultaneous browser windows do not steal desktop focus from each other.

## Verification
Run targeted tests with:
```powershell
dotnet test <Project>\<Project>.csproj --filter TestCategory=<Category>
```

## Keeping Study Notes Up to Date
- Whenever a new Selenium lesson project, Page Object pattern, XPath technique, or wait helper is added, automatically update `LEARNING_NOTES.md` (Solution Map, key concepts, and CLI commands) and add new XPath patterns to [xpath-cheatsheet.md](./references/xpath-cheatsheet.md) when helpful.

