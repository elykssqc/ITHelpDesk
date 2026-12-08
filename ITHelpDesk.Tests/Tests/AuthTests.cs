using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ITHelpDesk.Tests.Config;
using ITHelpDesk.Tests.Pages;

namespace ITHelpDesk.Tests.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class AuthTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { IgnoreHTTPSErrors = true };

    [Test]
    public async Task TC01_RegisterNewRequesterAccount_Succeeds()
    {
        var register = new RegisterPage(Page);
        var uniqueEmail = $"req_{Guid.NewGuid():N}@company.local";

        await register.RegisterAsync("Test Requester", uniqueEmail, "Operations", "User@123");

        Assert.That(Page.Url, Does.Contain("/Account/Login"));
        var bodyText = await Page.InnerTextAsync("body");
        Assert.That(bodyText, Does.Contain("Registration successful!"));
    }

    [Test]
    public async Task TC02_RegisterDuplicateEmail_ShowsError()
    {
        var register = new RegisterPage(Page);
        await register.RegisterAsync("Duplicate Marcus", TestSettings.RequesterEmail, "IT", "User@123");

        var bodyText = await Page.InnerTextAsync("body");
        Assert.That(bodyText, Does.Contain("already exists").Or.Contain("Error").Or.Contain("Invalid"));
    }

    [Test]
    public async Task TC03_ValidLogin_AuthenticatesUser()
    {
        var login = new LoginPage(Page);
        await login.LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);

        var bodyText = await Page.InnerTextAsync("body");
        Assert.That(bodyText, Does.Contain("Sign out"));
    }

    [Test]
    public async Task TC04_InvalidPassword_RejectsLogin()
    {
        var login = new LoginPage(Page);
        await login.LoginAsync(TestSettings.RequesterEmail, "WrongPass!999");

        Assert.That(Page.Url, Does.Contain("/Account/Login"));
        var bodyText = await Page.InnerTextAsync("body");
        Assert.That(bodyText, Does.Not.Contain("Sign out"));
    }

    [Test]
    public async Task TC05_UnauthenticatedAccessRedirects_AndLogoutClearsSession()
    {
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Tickets");
        Assert.That(Page.Url, Does.Contain("/Account/Login"));

        var login = new LoginPage(Page);
        await login.LoginAsync(TestSettings.RequesterEmail, TestSettings.RequesterPassword);
        await login.LogoutAsync();

        var bodyText = await Page.InnerTextAsync("body");
        Assert.That(bodyText, Does.Contain("Sign in"));
    }
}