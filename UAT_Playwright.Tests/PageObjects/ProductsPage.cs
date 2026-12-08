using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_Playwright.Tests.PageObjects;

// ==========================================
// PLAYWRIGHT PAGE OBJECT 2: PRODUCTS PAGE
// ==========================================
public class ProductsPage
{
    private readonly IPage _page;

    public ILocator PageTitle => _page.Locator(".title");
    public ILocator CartBadge => _page.Locator(".shopping_cart_badge");
    public ILocator CartLink => _page.Locator(".shopping_cart_link");
    public ILocator SortDropdown => _page.Locator("[data-test='product-sort-container']");
    public ILocator FirstProductName => _page.Locator(".inventory_item_name").First;

    public ProductsPage(IPage page)
    {
        _page = page;
    }

    // Chained locators: find the specific product card containing 'productName', then click its button!
    // Much cleaner and more resilient than walking up parent '/../../..' XPaths.
    public async Task AddProductToCartAsync(string productName)
    {
        ILocator productCard = _page
            .Locator(".inventory_item")
            .Filter(new() { HasText = productName });

        await productCard.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();
    }

    // Built-in dropdown helper — no extra Selenium.Support SelectElement needed!
    public async Task SortByValueAsync(string sortValue)
    {
        await SortDropdown.SelectOptionAsync(sortValue);
    }

    public async Task<CartPage> OpenCartAsync()
    {
        await CartLink.ClickAsync();
        return new CartPage(_page);
    }
}

