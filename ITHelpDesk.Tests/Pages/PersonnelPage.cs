using Microsoft.Playwright;
using ITHelpDesk.Tests.Config;

namespace ITHelpDesk.Tests.Pages;

public class PersonnelPage
{
    private readonly IPage _page;

    public PersonnelPage(IPage page) => _page = page;

    public async Task GotoIndexAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Personnel");

    public async Task GotoCreateAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Personnel/Create");

    public async Task CreateStaffAsync(string role, string fullName, string email, string password, string? specialization = null, int maxTickets = 5)
    {
        await GotoCreateAsync();
        await _page.SelectOptionAsync("select[name='role']", role);
        await _page.FillAsync("input[name='fullName']", fullName);
        await _page.FillAsync("input[name='email']", email);
        await _page.FillAsync("input[name='password']", password);

        if (role == "Technician" && !string.IsNullOrWhiteSpace(specialization))
        {
            await _page.FillAsync("input[name='specialization']", specialization);
            var maxInput = _page.Locator("input[name='maxActiveTickets']");
            if (await maxInput.CountAsync() > 0)
                await maxInput.FillAsync(maxTickets.ToString());
        }

        await _page.ClickAsync("form:not([action*='Logout']) button[type='submit']");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}