using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC03_LoginInvalidCredentials : PageTest
{
    [Test]
    public async Task LoginUser_WithIncorrectCredentials_ShouldShowError()
    {
        await Page.GotoAsync("https://automationexercise.com");

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("a[href='/login']");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        await Page.FillAsync("input[data-qa='login-email']", "wrong@email.com");
        await Page.FillAsync("input[data-qa='login-password']", "wrongpassword");
        await Page.ClickAsync("button[data-qa='login-button']");

        await Expect(Page.Locator("p:has-text('Your email or password is incorrect!')"))
            .ToBeVisibleAsync();
    }
}