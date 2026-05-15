using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC09_SearchProduct : PageTest
{
    [Test]
    public async Task SearchProduct_WithKeyword_ShouldReturnResults()
    {
        await Page.GotoAsync("https://automationexercise.com/products");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.FillAsync("input#search_product", "Dress");
        await Page.ClickAsync("button#submit_search");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        await Expect(Page.Locator("h2.title.text-center:has-text('Searched Products')"))
            .ToBeVisibleAsync();

        var results = await Page.Locator(".features_items .col-sm-4").CountAsync();
        Assert.That(results, Is.GreaterThan(0));
    }
}