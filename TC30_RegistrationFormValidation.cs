using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace AutomationExercise;

[TestFixture]
public class TC30_RegistrationFormValidation : PageTest
{
    [Test]
    public async Task RegistrationForm_EmptyFields_ShouldNotSubmit()
    {
        await Page.GotoAsync("https://automationexercise.com/login");
        await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.DOMContentLoaded);

        try
        {
            await Page.Locator("button.fc-button.fc-cta-consent")
                .ClickAsync(new() { Timeout = 5000 });
        }
        catch { }

        await Page.ClickAsync("button[data-qa='signup-button']");

        Assert.That(Page.Url, Does.Contain("/login"),
            "Formularul gol nu trebuie sa fie trimis");

        var emailInput = Page.Locator("input[data-qa='signup-email']");
        var validationMessage = await emailInput.EvaluateAsync<string>(
            "el => el.validationMessage");
        Assert.That(validationMessage, Is.Not.Empty,
            "Trebuie sa apara un mesaj de validare pentru campul gol");
    }
}