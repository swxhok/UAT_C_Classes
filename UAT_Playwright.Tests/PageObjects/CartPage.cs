using System.Threading.Tasks;
using Microsoft.Playwright;

namespace UAT_Playwright.Tests.PageObjects;

// ==========================================
// PLAYWRIGHT PAGE OBJECT 3: SHOPPING CART PAGE
// ==========================================
public class CartPage
{
    private readonly IPage _page;

    public ILocator PageTitle => _page.Locator(".title");
    public ILocator CartBadge => _page.Locator(".shopping_cart_badge");

    public CartPage(IPage page)
    {
        _page = page;
    }

    public ILocator GetCartItemByName(string productName)
    {
        return _page.Locator(".inventory_item_name", new() { HasText = productName });
    }

    public async Task RemoveProductAsync(string productName)
    {
        ILocator cartRow = _page
            .Locator(".cart_item")
            .Filter(new() { HasText = productName });

        await cartRow.GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();
    }
}

