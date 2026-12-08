using Microsoft.Playwright;
using ITHelpDesk.Tests.Config;

namespace ITHelpDesk.Tests.Pages;

public class TicketCreatePage
{
    private readonly IPage _page;

    public TicketCreatePage(IPage page) => _page = page;

    public async Task GotoAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Tickets/Create");

    public async Task CreateTicketAsync(string subject, string priority, string description, bool selectFirstTech = false)
    {
        await GotoAsync();
        await _page.FillAsync("input[name='Subject']", subject);
        await _page.SelectOptionAsync("select[name='Priority']", priority);

        var catSelect = _page.Locator("select[name='CategoryId']");
        if (await catSelect.CountAsync() > 0)
        {
            var options = await catSelect.Locator("option").AllAsync();
            foreach (var opt in options)
            {
                var val = await opt.GetAttributeAsync("value");
                if (!string.IsNullOrWhiteSpace(val) && val != "0")
                {
                    await catSelect.SelectOptionAsync(val);
                    break;
                }
            }
        }

        if (selectFirstTech)
        {
            var techSelect = _page.Locator("select[name='AssignedTechnicianId']");
            if (await techSelect.CountAsync() > 0)
            {
                var options = await techSelect.Locator("option").AllAsync();
                foreach (var opt in options)
                {
                    var val = await opt.GetAttributeAsync("value");
                    if (!string.IsNullOrWhiteSpace(val) && val != "0")
                    {
                        await techSelect.SelectOptionAsync(val);
                        break;
                    }
                }
            }
        }

        await _page.FillAsync("textarea[name='Description']", description);
        await _page.ClickAsync("form:not([action*='Logout']) button[type='submit']");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}

public class TicketListPage
{
    private readonly IPage _page;

    public TicketListPage(IPage page) => _page = page;

    public async Task GotoAsync() =>
        await _page.GotoAsync($"{TestSettings.BaseUrl}/Tickets");

    public async Task SearchAsync(string query)
    {
        await _page.FillAsync("#ajaxSearchInput", query);
        await _page.WaitForTimeoutAsync(400);
    }

    public async Task FilterByStatusAsync(string status)
    {
        await _page.SelectOptionAsync("#ajaxStatusSelect", status);
        await _page.WaitForTimeoutAsync(400);
    }
}