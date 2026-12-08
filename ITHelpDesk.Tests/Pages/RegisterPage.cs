using Microsoft.Playwright;
using ITHelpDesk.Tests.Config;

namespace ITHelpDesk.Tests.Pages;

public class RegisterPage
{
    private readonly IPage _page;

    public RegisterPage(IPage page) => _page = page;

    public async Task GotoAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Account/Register");

    public async Task RegisterAsync(string fullName, string email, string department, string password)
    {
        await GotoAsync();
        await _page.FillAsync("input[name='FullName'], input[name='fullName']", fullName);
        await _page.FillAsync("input[name='Email'], input[name='email']", email);

        var deptInput = _page.Locator("input[name='Department'], input[name='department']");
        if (await deptInput.CountAsync() > 0)
            await deptInput.First.FillAsync(department);

        await _page.FillAsync("input[name='PasswordHash'], input[name='Password'], input[name='password']", password);

        var confirmInput = _page.Locator("input[name='ConfirmPassword'], input[name='confirmPassword']");
        if (await confirmInput.CountAsync() > 0)
            await confirmInput.First.FillAsync(password);

        await _page.ClickAsync("button[type='submit']");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}