using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC12_AddProductsToCart : PageTest
{
    [Test]
    public async Task AddProducts_ToCart_ShouldAppearInCart()
    {
        await Page.GotoAsync("https://automationexercise.com/products");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        var firstProduct = Page.Locator(".features_items .col-sm-4").First;
        await firstProduct.HoverAsync();
        await firstProduct.Locator("a.add-to-cart").First.ClickAsync();

        await Page.WaitForSelectorAsync("button:has-text('Continue Shopping')");
        await Page.ClickAsync("button:has-text('Continue Shopping')");

        var secondProduct = Page.Locator(".features_items .col-sm-4").Nth(1);
        await secondProduct.HoverAsync();
        await secondProduct.Locator("a.add-to-cart").First.ClickAsync();

        await Page.WaitForSelectorAsync("u:has-text('View Cart')");
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        var cartItems = await Page.Locator("table#cart_info_table tbody tr").CountAsync();
        Assert.That(cartItems, Is.GreaterThanOrEqualTo(2));

        await Expect(Page.Locator("td.cart_price").First).ToBeVisibleAsync();
        await Expect(Page.Locator("td.cart_total").First).ToBeVisibleAsync();
    }
}