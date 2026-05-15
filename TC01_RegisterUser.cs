using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC01_RegisterUser : PageTest
{
    [Test]
    public async Task RegisterUser_ShouldCreateAccountSuccessfully()
    {
        var email = $"user{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}@test.com";

        await Page.GotoAsync("https://automationexercise.com");

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("a[href='/login']");

        await Page.FillAsync("input[data-qa='signup-name']", "TestUser");
        await Page.FillAsync("input[data-qa='signup-email']", email);
        await Page.ClickAsync("button[data-qa='signup-button']");

        // Așteaptă să ajungă pe pagina de signup
        await Page.WaitForURLAsync("**/signup**");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        await Page.CheckAsync("input#id_gender1");
        await Page.FillAsync("input[data-qa='password']", "Test@1234");
        await Page.SelectOptionAsync("select[data-qa='days']", "10");
        await Page.SelectOptionAsync("select[data-qa='months']", "January");
        await Page.SelectOptionAsync("select[data-qa='years']", "1990");
        await Page.FillAsync("input[data-qa='first_name']", "John");
        await Page.FillAsync("input[data-qa='last_name']", "Doe");
        await Page.FillAsync("input[data-qa='address']", "123 Test Street");
        await Page.SelectOptionAsync("select[data-qa='country']", "United States");
        await Page.FillAsync("input[data-qa='state']", "California");
        await Page.FillAsync("input[data-qa='city']", "Los Angeles");
        await Page.FillAsync("input[data-qa='zipcode']", "90001");
        await Page.FillAsync("input[data-qa='mobile_number']", "5551234567");
        await Page.ClickAsync("button[data-qa='create-account']");

        // Așteaptă pagina de confirmare
        await Page.WaitForURLAsync("**/account_created**");
        await Expect(Page.Locator("h2[data-qa='account-created']")).ToBeVisibleAsync();

        await Page.ClickAsync("a[data-qa='continue-button']");
        await Expect(Page.Locator("li a:has-text('Logged in as')")).ToBeVisibleAsync();

        await Page.ClickAsync("a[href='/delete_account']");
        await Expect(Page.GetByText("Account Deleted!")).ToBeVisibleAsync();
    }
}