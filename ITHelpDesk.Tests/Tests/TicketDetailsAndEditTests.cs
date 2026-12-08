using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ITHelpDesk.Tests.Config;
using ITHelpDesk.Tests.Pages;

namespace ITHelpDesk.Tests.Tests;

[TestFixture]
public class TicketDetailsAndEditTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { IgnoreHTTPSErrors = true };

    [Test]
    public async Task TC16_ViewTicketDetails_DisplaysMetadataAndDescription()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await new TicketListPage(Page).GotoAsync();
        await Page.Locator("#ticketsTableBody a:has-text('View')").First.ClickAsync();

        Assert.That(Page.Url, Does.Contain("/Tickets/Details/"));
        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain("Description").Or.Contain("Marcus Chen"));
    }

    [Test]
    public async Task TC17_PostCommentUpdate_AppendsToActivityLog()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await new TicketListPage(Page).GotoAsync();
        await Page.Locator("#ticketsTableBody a:has-text('View')").First.ClickAsync();

        var comment = $"FollowUp_{Guid.NewGuid().ToString()[..6]}";
        await Page.FillAsync("textarea[name='notes']", comment);
        await Page.ClickAsync("button:has-text('Post Update')");

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain(comment));
    }

    [Test]
    public async Task TC18_RequesterDetailsView_HidesEditButtonAndInternalNotes()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await new TicketListPage(Page).GotoAsync();
        await Page.Locator("#ticketsTableBody a:has-text('View')").First.ClickAsync();

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Not.Contain("Edit Ticket"));
        Assert.That(body, Does.Not.Contain("Internal Staff Note"));
    }

    [Test]
    public async Task TC19_TechnicianEdit_UpdatesStatusWithoutTechnicianDropdown()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.TechEmail, TestSettings.TechPassword);
        await new TicketListPage(Page).GotoAsync();
        await Page.Locator("#ticketsTableBody a:has-text('Edit')").First.ClickAsync();

        Assert.That(await Page.Locator("select[name='AssignedTechnicianId']").CountAsync(), Is.EqualTo(0));
        await Page.SelectOptionAsync("select[name='Status']", "In Progress");
        await Page.ClickAsync("form:not([action*='Logout']) button[type='submit']");

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain("In Progress"));
    }

    [Test]
    public async Task TC20_AdminEdit_CanReassignTechnician()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        await new TicketListPage(Page).GotoAsync();
        await Page.Locator("#ticketsTableBody a:has-text('Edit')").First.ClickAsync();

        var techSelect = Page.Locator("select[name='AssignedTechnicianId']");
        Assert.That(await techSelect.CountAsync(), Is.GreaterThan(0));
        await Page.ClickAsync("form:not([action*='Logout']) button[type='submit']");

        Assert.That(Page.Url, Does.Contain("/Tickets/Details/"));
    }
}