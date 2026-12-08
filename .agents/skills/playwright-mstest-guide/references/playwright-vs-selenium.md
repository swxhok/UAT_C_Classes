# Playwright vs. Selenium Quick Reference

| Concept | Selenium 4 (C#) | Playwright (C#) |
| --- | --- | --- |
| Browser controller | `IWebDriver` (`new ChromeDriver()`) | `IPage` (provided by `PageTest`) |
| Setup & Teardown | Manual `[TestInitialize]` + `[TestCleanup]` (`Quit()`) | Automatic via `PageTest` inheritance |
| Element reference | `IWebElement` (`FindElement(By.*)`) | Lazy `ILocator` (`GetByRole`, `GetByPlaceholder`, `Locator`) |
| Waiting | Manual `ImplicitWait` + `WebDriverWait` | Built-in auto-waiting on actions & `Expect(...)` |
| Assertions | `Assert.AreEqual(expected, element.Text)` | `await Expect(locator).ToHaveTextAsync(expected)` |
| Dropdowns | `SelectElement` (`Selenium.Support`) | `await locator.SelectOptionAsync(value)` |
| Card-scoped button | Parent XPath `//div[text()="..."]/../../..//button` | `page.Locator(".card").Filter(new() { HasText = "..." }).GetByRole(...)` |
| Parallelism | Headed Chrome often needs `[DoNotParallelize]` | Parallel by default with isolated browser contexts |

