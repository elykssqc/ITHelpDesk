namespace ITHelpDesk.Tests.Config;

public static class TestSettings
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("HELPDESK_BASE_URL") ?? "https://localhost:7002";

    public const string AdminEmail = "admin@helpdesk.local";
    public const string AdminPassword = "Admin@123";

    public const string TechEmail = "alex.tech@helpdesk.local";
    public const string TechPassword = "Tech@123";

    public const string RequesterEmail = "marcus.chen@company.local";
    public const string RequesterPassword = "User@123";
}