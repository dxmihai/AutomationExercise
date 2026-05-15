using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC13_VerifyProductQuantity : PageTest
{
    [Test]
    public async Task ProductQuantity_InCart_ShouldMatchSelected()
    {
        await Page.GotoAsync("https://automationexercise.com/product_details/1");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Expect(Page.Locator(".product-information h2")).ToBeVisibleAsync();

        await Page.Locator("input#quantity").ClearAsync();
        await Page.FillAsync("input#quantity", "4");

        await Page.ClickAsync("button:has-text('Add to cart')");
        await Page.WaitForSelectorAsync("u:has-text('View Cart')");
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        var quantity = await Page.Locator("td.cart_quantity button").First.InnerTextAsync();
        Assert.That(quantity.Trim(), Is.EqualTo("4"));
    }
}