using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC04_LogoutUser : PageTest
{
    private string _email = "";
    private const string Password = "Test@1234";

    [SetUp]
    public async Task SetUp()
    {
        _email = $"user{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}@test.com";

        await Page.GotoAsync("https://automationexercise.com");

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("input[data-qa='signup-name']", "TestUser");
        await Page.FillAsync("input[data-qa='signup-email']", _email);
        await Page.ClickAsync("button[data-qa='signup-button']");

        await Page.WaitForURLAsync("**/signup**");
        await Page.CheckAsync("input#id_gender1");
        await Page.FillAsync("input[data-qa='password']", Password);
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

        await Page.WaitForURLAsync("**/account_created**");
        await Page.ClickAsync("a[data-qa='continue-button']");
    }

    [Test]
    public async Task LogoutUser_AfterLogin_ShouldRedirectToLogin()
    {
        await Expect(Page.Locator("li a:has-text('Logged in as')")).ToBeVisibleAsync();

        await Page.ClickAsync("a[href='/logout']");
        await Page.WaitForURLAsync("**/login**");

        await Expect(Page.GetByText("Login to your account")).ToBeVisibleAsync();
    }
}