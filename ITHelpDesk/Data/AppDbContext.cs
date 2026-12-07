using ITHelpDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace ITHelpDesk.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
    public DbSet<ItPersonnel> ItPersonnel => Set<ItPersonnel>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketUpdate> TicketUpdates => Set<TicketUpdate>();
}