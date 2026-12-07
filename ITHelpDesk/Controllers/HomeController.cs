using System.Diagnostics;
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
        ViewBag.TotalTickets = await _context.SupportTickets.CountAsync();
        ViewBag.OpenTickets = await _context.SupportTickets.CountAsync(t => t.Status == "Open");
        ViewBag.InProgressTickets = await _context.SupportTickets.CountAsync(t => t.Status == "In Progress");
        ViewBag.ResolvedTickets = await _context.SupportTickets.CountAsync(t => t.Status == "Resolved");
        ViewBag.TotalTechnicians = await _context.ItPersonnel.CountAsync();

        var recentTickets = await _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .Include(t => t.AssignedTechnician)
                .ThenInclude(tech => tech!.User)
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