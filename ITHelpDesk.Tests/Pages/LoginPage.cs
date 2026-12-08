using Microsoft.Playwright;
using ITHelpDesk.Tests.Config;

namespace ITHelpDesk.Tests.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    public async Task GotoAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Account/Login");

    public async Task LoginAsync(string email, string password)
    {
        await GotoAsync();
        await _page.FillAsync("input[name='email'], input[type='email']", email);
        await _page.FillAsync("input[name='password'], input[type='password']", password);
        await _page.ClickAsync("button[type='submit']");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task LogoutAsync()
    {
        var logoutBtn = _page.Locator("form[action*='Logout'] button[type='submit']");
        if (await logoutBtn.CountAsync() > 0)
        {
            await logoutBtn.First.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}