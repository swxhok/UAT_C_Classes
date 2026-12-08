# Relative XPath Cheatsheet

Avoid absolute XPaths (`/html/body/div[1]/...`). Use relative XPaths (`//...`) instead:

| Pattern | Example | When to Use |
| --- | --- | --- |
| Exact text | `//h1[text()="Welcome to Skipton Online"]` | Element has stable, exact visible text. |
| Partial text | `//h1[contains(text(),"Welcome to")]` | Text is long or partially dynamic. |
| Nested text | `//button[contains(.,"Log in")]` | Button text lives inside a child `<span>`. |
| By `@id` / `@name` | `//input[@id="loginId"]` / `//input[@name="LoginId"]` | Form inputs with unique IDs or names. |
| Wildcard + custom attribute | `//*[@data-test="username"]` | Any tag carrying a `data-test` or `data-bind` attribute. |
| Partial `@class` | `//span[contains(@class,"shopping_cart_badge")]` | Element may have multiple CSS classes. |
| Child navigation (`/`) | `//a[@class="shopping_cart_link"]/span` | Direct child element under a known parent. |
| Parent navigation (`/..`) | `//div[text()="Sauce Labs Backpack"]/../../..//button` | Find a button inside the same card as a known label. |

## Tips
- Test XPaths live in Chrome/Edge DevTools (`F12` -> Elements tab -> `Ctrl + F`).
- XPaths are **case-sensitive**.
- Keep all XPath expressions as `private static readonly By` fields inside Page Objects.

