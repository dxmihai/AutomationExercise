using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC29_EmptyCartState : PageTest
{
    [Test]
    public async Task EmptyCart_ShouldShowEmptyMessage()
    {
        await Page.GotoAsync("https://automationexercise.com/view_cart");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Expect(Page.Locator("#empty_cart")).ToBeVisibleAsync();
        await Expect(Page.Locator("a:has-text('here')")).ToBeVisibleAsync();
    }
}