using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ITHelpDesk.Tests.Config;
using ITHelpDesk.Tests.Pages;

namespace ITHelpDesk.Tests.Tests;

[TestFixture]
public class TicketCreationTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { IgnoreHTTPSErrors = true };

    [Test]
    public async Task TC06_CreateTicketAsRequester_RedirectsToDashboardWithSuccess()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        var subject = $"AutoVPN_{Guid.NewGuid().ToString()[..6]}";

        await new TicketCreatePage(Page).CreateTicketAsync(
            subject, "High", "VPN disconnects periodically during calls.");

        Assert.That(Page.Url, Does.Contain("/Home/Dashboard"));
        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain("created successfully"));
        Assert.That(body, Does.Contain(subject));
    }

    [Test]
    public async Task TC07_NewTicket_HasGeneratedNumberAndOpenStatus()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        var subject = $"StatusCheck_{Guid.NewGuid().ToString()[..6]}";

        await new TicketCreatePage(Page).CreateTicketAsync(
            subject, "Medium", "Checking generated ticket number and Open status.");

        await new TicketListPage(Page).GotoAsync();
        var row = Page.Locator("#ticketsTableBody tr", new() { HasTextString = subject });
        await row.WaitForAsync(new() { Timeout = 10000 });
        var rowText = await row.InnerTextAsync();

        Assert.That(Regex.IsMatch(rowText, @"TCK-\d{4}-\d{3}"), Is.True);
        Assert.That(rowText, Does.Contain("Open"));
    }

    [Test]
    public async Task TC08_CreateTicketWithMissingRequiredFields_StaysOnCreatePage()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await new TicketCreatePage(Page).GotoAsync();
        await Page.ClickAsync("form:not([action*='Logout']) button[type='submit']");

        Assert.That(Page.Url, Does.Contain("/Tickets/Create"));
    }

    [Test]
    public async Task TC09_RequesterTicket_DefaultsToUnassigned()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        var subject = $"UnassignedCheck_{Guid.NewGuid().ToString()[..6]}";

        await new TicketCreatePage(Page).CreateTicketAsync(
            subject, "Low", "Should remain unassigned until admin assigns.");

        await new TicketListPage(Page).GotoAsync();
        var row = Page.Locator("#ticketsTableBody tr", new() { HasTextString = subject });
        await row.WaitForAsync(new() { Timeout = 10000 });
        await row.Locator("a:has-text('View')").ClickAsync();

        var detailsText = await Page.InnerTextAsync("body");
        Assert.That(detailsText, Does.Contain("Unassigned"));
    }

    [Test]
    public async Task TC10_AdminCreateTicket_CanAssignTechnician()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        var subject = $"AdminAssigned_{Guid.NewGuid().ToString()[..6]}";

        await new TicketCreatePage(Page).CreateTicketAsync(
            subject, "High", "Assigned during creation by Admin.", selectFirstTech: true);

        await new TicketListPage(Page).GotoAsync();
        var row = Page.Locator("#ticketsTableBody tr", new() { HasTextString = subject });
        await row.WaitForAsync(new() { Timeout = 10000 });
        var rowText = await row.InnerTextAsync();

        Assert.That(rowText, Does.Not.Contain("Unassigned"));
    }
}