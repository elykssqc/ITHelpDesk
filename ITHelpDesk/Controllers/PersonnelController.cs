using ITHelpDesk.Data;
using ITHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITHelpDesk.Controllers;

[Authorize(Roles = "Admin")]
public class PersonnelController : Controller
{
    private readonly AppDbContext _context;

    public PersonnelController(AppDbContext context)
    {
        _context = context;
    }

    // List all Staff (Admins + Technicians)
    public async Task<IActionResult> Index()
    {
        var staffUsers = await _context.Users
            .Where(u => u.Role == "Admin" || u.Role == "Technician")
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .ToListAsync();

        ViewBag.PersonnelProfiles = await _context.ItPersonnel
            .ToDictionaryAsync(p => p.UserId);

        return View(staffUsers);
    }

    // GET: Form to create a new Technician or Admin
    public IActionResult Create()
    {
        return View();
    }

    // POST: Create Staff Account (Admin or Technician)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string fullName,
        string email,
        string password,
        string role,
        string department,
        string? specialization,
        int maxActiveTickets = 5)
    {
        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Name, email, and password are required.";
            return View();
        }

        if (role != "Admin" && role != "Technician")
        {
            ViewBag.Error = "Invalid staff role selected.";
            return View();
        }

        if (role == "Technician" && string.IsNullOrWhiteSpace(specialization))
        {
            ViewBag.Error = "Specialization is required for Technician accounts.";
            return View();
        }

        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            ViewBag.Error = "An account with this email already exists.";
            return View();
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = password,
            Department = string.IsNullOrWhiteSpace(department) ? "IT Support" : department,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        if (role == "Technician")
        {
            var techProfile = new ItPersonnel
            {
                UserId = user.UserId,
                Specialization = specialization!,
                AvailabilityStatus = "Available",
                MaxActiveTickets = maxActiveTickets > 0 ? maxActiveTickets : 5
            };

            _context.ItPersonnel.Add(techProfile);
            await _context.SaveChangesAsync();
        }

        TempData["Success"] = $"{role} account for {user.FullName} created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Toggle availability status for Technicians
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var tech = await _context.ItPersonnel.FindAsync(id);
        if (tech != null)
        {
            tech.AvailabilityStatus = tech.AvailabilityStatus == "Available" ? "Busy" : "Available";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Technician availability updated.";
        }
        return RedirectToAction(nameof(Index));
    }
}