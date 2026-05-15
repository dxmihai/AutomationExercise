using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC06_ContactUs : PageTest
{
    [Test]
    public async Task ContactUs_SubmitForm_ShouldShowSuccess()
    {
        await Page.GotoAsync("https://automationexercise.com");

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("a[href='/contact_us']");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        await Expect(Page.GetByText("Get In Touch")).ToBeVisibleAsync();

        await Page.FillAsync("input[data-qa='name']", "John Tester");
        await Page.FillAsync("input[data-qa='email']", "john@test.com");
        await Page.FillAsync("input[data-qa='subject']", "Test Subject");
        await Page.FillAsync("textarea[data-qa='message']", "This is a test message.");

        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();
        await Page.ClickAsync("input[data-qa='submit-button']");

        await Expect(Page.Locator("div.status.alert.alert-success")).ToBeVisibleAsync();

        await Page.ClickAsync("a.btn.btn-success");
        Assert.That(Page.Url, Does.Contain("automationexercise.com"));
    }
}