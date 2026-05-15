using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC08_AllProducts : PageTest
{
    [Test]
    public async Task AllProducts_ClickFirstProduct_ShouldShowDetailPage()
    {
        await Page.GotoAsync("https://automationexercise.com");

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("a[href='/products']");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        await Expect(Page.Locator("h2.title.text-center")).ToBeVisibleAsync();

        var count = await Page.Locator(".features_items .col-sm-4").CountAsync();
        Assert.That(count, Is.GreaterThan(0));

        await Page.Locator(".features_items .col-sm-4").First
            .Locator("a:has-text('View Product')").ClickAsync();

        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        Assert.That(Page.Url, Does.Contain("/product_details/"));
        await Expect(Page.Locator(".product-information h2")).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information p:has-text('Category')")).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information span span")).ToBeVisibleAsync();
    }
}