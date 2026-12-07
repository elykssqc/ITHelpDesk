using System.Security.Claims;
using ITHelpDesk.Data;
using ITHelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITHelpDesk.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly AppDbContext _context;

    public TicketsController(AppDbContext context)
    {
        _context = context;
    }

    // READ: List tickets filtered by user role
    public async Task<IActionResult> Index(string? status, string? search)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .Include(t => t.AssignedTechnician)
                .ThenInclude(tech => tech!.User)
            .AsQueryable();

        if (User.IsInRole("Requester"))
        {
            query = query.Where(t => t.UserId == currentUserId);
        }
        else if (User.IsInRole("Technician"))
        {
            query = query.Where(t => t.AssignedTechnician != null && t.AssignedTechnician.UserId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Subject.Contains(search) || t.TicketNumber.Contains(search));

        ViewBag.SelectedStatus = status ?? "All";
        ViewBag.SearchQuery = search ?? "";

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(tickets);
    }

    // AJAX ENDPOINT: Asynchronous ticket filtering respecting user role
    [HttpGet]
    public async Task<IActionResult> FilterTickets(string? status, string? search)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .Include(t => t.AssignedTechnician)
                .ThenInclude(tech => tech!.User)
            .AsQueryable();

        if (User.IsInRole("Requester"))
        {
            query = query.Where(t => t.UserId == currentUserId);
        }
        else if (User.IsInRole("Technician"))
        {
            query = query.Where(t => t.AssignedTechnician != null && t.AssignedTechnician.UserId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Subject.Contains(search) || t.TicketNumber.Contains(search));

        var results = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.TicketId,
                t.TicketNumber,
                t.Subject,
                CategoryName = t.Category != null ? t.Category.CategoryName : "General",
                RequesterName = t.Requester != null ? t.Requester.FullName : "Unknown",
                TechnicianName = t.AssignedTechnician != null && t.AssignedTechnician.User != null
                    ? t.AssignedTechnician.User.FullName
                    : "Unassigned",
                t.Priority,
                t.Status,
                CreatedAt = t.CreatedAt.ToString("MMM dd, yyyy")
            })
            .ToListAsync();

        return Json(results);
    }

    // READ: Single ticket details + activity updates
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .Include(t => t.AssignedTechnician)
                .ThenInclude(tech => tech!.User)
            .Include(t => t.Updates)
                .ThenInclude(u => u.Author)
            .FirstOrDefaultAsync(t => t.TicketId == id);

        if (ticket == null) return NotFound();

        return View(ticket);
    }

    // CREATE: GET
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View();
    }

    // CREATE: POST -> Redirects directly to Dashboard
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupportTicket ticket)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdClaim, out int currentUserId))
        {
            ticket.UserId = currentUserId;
        }

        if (!User.IsInRole("Admin"))
        {
            ticket.AssignedTechnicianId = null;
        }

        ticket.TicketNumber = $"TCK-{DateTime.Now:yyyy}-{Random.Shared.Next(100, 999)}";
        ticket.Status = "Open";
        ticket.CreatedAt = DateTime.Now;
        ticket.UpdatedAt = DateTime.Now;

        ModelState.Remove("TicketNumber");
        ModelState.Remove("UserId");

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(ticket);
        }

        _context.SupportTickets.Add(ticket);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Ticket {ticket.TicketNumber} created successfully.";
        return RedirectToAction("Dashboard", "Home");
    }

    // UPDATE: GET (Admins and Technicians only)
    [Authorize(Roles = "Admin,Technician")]
    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _context.SupportTickets.FindAsync(id);
        if (ticket == null) return NotFound();

        await PopulateDropdownsAsync();
        return View(ticket);
    }

    // UPDATE: POST (Admins and Technicians only; only Admins can reassign technicians)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Technician")]
    public async Task<IActionResult> Edit(int id, SupportTicket ticket)
    {
        if (id != ticket.TicketId) return BadRequest();

        ModelState.Remove("TicketNumber");

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(ticket);
        }

        var existing = await _context.SupportTickets.FindAsync(id);
        if (existing == null) return NotFound();

        existing.CategoryId = ticket.CategoryId;
        if (User.IsInRole("Admin"))
        {
            existing.AssignedTechnicianId = ticket.AssignedTechnicianId;
        }
        existing.Subject = ticket.Subject;
        existing.Description = ticket.Description;
        existing.Priority = ticket.Priority;
        existing.Status = ticket.Status;
        existing.UpdatedAt = DateTime.Now;

        if (ticket.Status == "Resolved" && existing.ResolvedAt == null)
            existing.ResolvedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Ticket {existing.TicketNumber} updated.";
        return RedirectToAction(nameof(Details), new { id = existing.TicketId });
    }

    // POST: Add a comment/update log to a ticket
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUpdate(int ticketId, string updateType, string notes, bool isInternalNote)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            TempData["Error"] = "Update note cannot be empty.";
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var update = new TicketUpdate
        {
            TicketId = ticketId,
            AuthorUserId = userId,
            UpdateType = string.IsNullOrWhiteSpace(updateType) ? "Comment" : updateType,
            Notes = notes,
            IsInternalNote = isInternalNote,
            CreatedAt = DateTime.Now
        };

        _context.TicketUpdates.Add(update);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Activity update added.";
        return RedirectToAction(nameof(Details), new { id = ticketId });
    }

    // DELETE: GET confirmation (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _context.SupportTickets
            .Include(t => t.Requester)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.TicketId == id);

        if (ticket == null) return NotFound();

        return View(ticket);
    }

    // DELETE: POST confirmed (Admin only)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ticket = await _context.SupportTickets.FindAsync(id);
        if (ticket != null)
        {
            _context.SupportTickets.Remove(ticket);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Ticket {ticket.TicketNumber} deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync()
    {
        ViewBag.Categories = new SelectList(
            await _context.TicketCategories.OrderBy(c => c.CategoryName).ToListAsync(),
            "CategoryId",
            "CategoryName");

        var techs = await _context.ItPersonnel
            .Include(p => p.User)
            .Select(p => new
            {
                p.TechnicianId,
                DisplayName = p.User != null ? $"{p.User.FullName} ({p.Specialization})" : $"Tech #{p.TechnicianId}"
            })
            .ToListAsync();

        ViewBag.Technicians = new SelectList(techs, "TechnicianId", "DisplayName");
    }
}