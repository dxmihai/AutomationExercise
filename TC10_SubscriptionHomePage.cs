using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC10_SubscriptionHomePage : PageTest
{
    [Test]
    public async Task Subscription_OnHomePage_ShouldShowSuccess()
    {
        await Page.GotoAsync("https://automationexercise.com");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("h2:has-text('Subscription')").First).ToBeVisibleAsync();

        var email = $"sub{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}@test.com";
        await Page.FillAsync("#susbscribe_email", email);
        await Page.ClickAsync("#subscribe");

        await Expect(Page.Locator("#success-subscribe")).ToBeVisibleAsync();
    }
}