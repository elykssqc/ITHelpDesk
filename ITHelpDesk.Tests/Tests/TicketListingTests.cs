using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ITHelpDesk.Tests.Config;
using ITHelpDesk.Tests.Pages;

namespace ITHelpDesk.Tests.Tests;

[TestFixture]
public class TicketListingTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { IgnoreHTTPSErrors = true };

    [Test]
    public async Task TC11_RequesterIndex_ShowsOnlyOwnTickets()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await new TicketListPage(Page).GotoAsync();

        var tableText = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        Assert.That(tableText, Does.Not.Contain("Elena Gomez"));
    }

    [Test]
    public async Task TC12_TechnicianIndex_ShowsAssignedTickets()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.TechEmail, TestSettings.TechPassword);
        await new TicketListPage(Page).GotoAsync();

        var tableText = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        Assert.That(tableText, Does.Not.Contain("Unassigned"));
    }

    [Test]
    public async Task TC13_AdminIndex_ShowsTicketsAcrossRequesters()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        await new TicketListPage(Page).GotoAsync();

        var tableText = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        Assert.That(tableText, Does.Contain("Marcus Chen"));
    }

    [Test]
    public async Task TC14_AjaxLiveSearch_FiltersMatchingTickets()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        var listPage = new TicketListPage(Page);
        await listPage.GotoAsync();

        var beforeText = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        await listPage.SearchAsync("VPN");
        var afterText = await Page.Locator("#ticketsTableBody").InnerTextAsync();

        Assert.That(afterText, Does.Contain("VPN"));
        Assert.That(afterText.Length, Is.LessThan(beforeText.Length));
    }

    [Test]
    public async Task TC15_StatusFilterAndRoleActionButtons_MatchPermissions()
    {
        var login = new LoginPage(Page);
        await login.LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        var listPage = new TicketListPage(Page);
        await listPage.GotoAsync();
        await listPage.FilterByStatusAsync("Resolved");

        var requesterActions = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        Assert.That(requesterActions, Does.Not.Contain("Delete"));
        Assert.That(requesterActions, Does.Not.Contain("Edit"));

        await login.LogoutAsync();
        await login.LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        await listPage.GotoAsync();
        var adminActions = await Page.Locator("#ticketsTableBody").InnerTextAsync();
        Assert.That(adminActions, Does.Contain("Edit"));
        Assert.That(adminActions, Does.Contain("Delete"));
    }
}