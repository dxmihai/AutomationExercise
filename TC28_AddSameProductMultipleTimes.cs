using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC28_AddSameProductMultipleTimes : PageTest
{
    [Test]
    public async Task AddSameProduct_MultipleTimes_ShouldIncrementQuantity()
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

        await firstProduct.HoverAsync();
        await firstProduct.Locator("a.add-to-cart").First.ClickAsync();
        await Page.WaitForSelectorAsync("u:has-text('View Cart')");
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        var cartRows = await Page.Locator("table#cart_info_table tbody tr").CountAsync();
        Assert.That(cartRows, Is.EqualTo(1), "Produsul duplicat trebuie sa apara o singura data");

        var quantity = await Page.Locator("td.cart_quantity button").First.InnerTextAsync();
        Assert.That(quantity.Trim(), Is.EqualTo("2"), "Cantitatea trebuie sa fie 2");
    }
}