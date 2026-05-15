using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC32_ProductListingPagination : PageTest
{
    [Test]
    public async Task ProductListing_ShouldDisplayMultipleProducts()
    {
        await Page.GotoAsync("https://automationexercise.com/products");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        var productCount = await Page.Locator(".features_items .col-sm-4").CountAsync();
        Assert.That(productCount, Is.GreaterThan(5),
            "Pagina de produse trebuie sa afiseze mai mult de 5 produse");

        var firstProduct = Page.Locator(".features_items .col-sm-4").First;
        await Expect(firstProduct.Locator("img").First).ToBeVisibleAsync();
        await Expect(firstProduct.Locator("p").First).ToBeVisibleAsync();
    }
}