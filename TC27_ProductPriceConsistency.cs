using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC27_ProductPriceConsistency : PageTest
{
    [Test]
    public async Task ProductPrice_ShouldMatchBetweenListAndDetailPage()
    {
        await Page.GotoAsync("https://automationexercise.com/products");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        var priceOnList = await Page.Locator(".features_items .col-sm-4")
            .First.Locator("h2").First.InnerTextAsync();

        await Page.Locator(".features_items .col-sm-4").First
            .Locator("a:has-text('View Product')").ClickAsync();
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        var priceOnDetail = await Page.Locator(".product-information span span").InnerTextAsync();

        Assert.That(priceOnDetail, Is.EqualTo(priceOnList),
            "Pretul de pe listing trebuie sa fie identic cu cel de pe pagina de detaliu");
    }
}