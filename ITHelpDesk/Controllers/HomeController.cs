using System.Diagnostics;
using System.Security.Claims;
using ITHelpDesk.Data;
using ITHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITHelpDesk.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .Include(t => t.AssignedTechnician)
                .ThenInclude(tech => tech!.User)
            .AsQueryable();

        if (User.IsInRole("Requester"))
        {
            query = query.Where(t => t.UserId == userId);
            ViewBag.DashboardTitle = "My Support Dashboard";
            ViewBag.DashboardSubtitle = "Track the status of your submitted IT requests.";
        }
        else if (User.IsInRole("Technician"))
        {
            query = query.Where(t => t.AssignedTechnician != null && t.AssignedTechnician.UserId == userId);
            ViewBag.DashboardTitle = "Technician Workbench";
            ViewBag.DashboardSubtitle = "Tickets currently assigned to your queue.";
        }
        else
        {
            ViewBag.DashboardTitle = "Admin Service Desk Dashboard";
            ViewBag.DashboardSubtitle = "System-wide overview of all ticket volume and active queues.";
        }

        ViewBag.TotalTickets = await query.CountAsync();
        ViewBag.OpenTickets = await query.CountAsync(t => t.Status == "Open");
        ViewBag.InProgressTickets = await query.CountAsync(t => t.Status == "In Progress");
        ViewBag.ResolvedTickets = await query.CountAsync(t => t.Status == "Resolved");
        ViewBag.TotalTechnicians = await _context.ItPersonnel.CountAsync();

        var recentTickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View(recentTickets);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}