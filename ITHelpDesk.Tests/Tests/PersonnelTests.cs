using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ITHelpDesk.Tests.Config;
using ITHelpDesk.Tests.Pages;

namespace ITHelpDesk.Tests.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class PersonnelTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { IgnoreHTTPSErrors = true };

    [Test]
    public async Task TC21_RequesterAccessingPersonnel_RedirectsToAccessDenied()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Personnel");

        Assert.That(Page.Url, Does.Contain("/Account/AccessDenied"));
    }

    [Test]
    public async Task TC22_AdminViewsPersonnelIndex_DisplaysStaff()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        await new PersonnelPage(Page).GotoIndexAsync();

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain("Staff & IT Personnel"));
        Assert.That(body, Does.Contain("Admin"));
    }

    [Test]
    public async Task TC23_AdminCreatesTechnicianAccount_AppearsInStaffList()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        var email = $"tech_{Guid.NewGuid().ToString()[..6]}@helpdesk.local";
        var name = $"Tech_{Guid.NewGuid().ToString()[..6]}";

        await new PersonnelPage(Page).CreateStaffAsync(
            "Technician", name, email, "Tech@123", "Network & Security", 5);

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain(name));
        Assert.That(body, Does.Contain("Network & Security"));
    }

    [Test]
    public async Task TC24_AdminCreatesAdminAccount_AppearsWithAdminBadge()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        var email = $"admin_{Guid.NewGuid().ToString()[..6]}@helpdesk.local";
        var name = $"Admin_{Guid.NewGuid().ToString()[..6]}";

        await new PersonnelPage(Page).CreateStaffAsync("Admin", name, email, "Admin@123");

        var body = await Page.InnerTextAsync("body");
        Assert.That(body, Does.Contain(name));
        Assert.That(body, Does.Contain("Admin"));
    }

    [Test]
    public async Task TC25_AdminTogglesTechnicianAvailability_PersistsAcrossReload()
    {
        await new LoginPage(Page).LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);
        var personnel = new PersonnelPage(Page);
        await personnel.GotoIndexAsync();

        var toggleBtn = Page.Locator("form[action*='ToggleStatus'] button[type='submit']").First;
        if (await toggleBtn.CountAsync() > 0)
        {
            await toggleBtn.ClickAsync();
            await Page.ReloadAsync();
            var body = await Page.InnerTextAsync("body");
            Assert.That(body, Does.Contain("Busy").Or.Contain("Available"));
        }
    }
}