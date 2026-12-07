using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITHelpDesk.Models;

[Table("ticket_categories")]
public class TicketCategory
{
    [Key]
    [Column("category_id")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(80)]
    [Column("category_name")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(255)]
    [Column("description")]
    public string? Description { get; set; }

    [Range(1, 720, ErrorMessage = "SLA hours must be between 1 and 720.")]
    [Column("sla_hours")]
    public int SlaHours { get; set; } = 24;

    public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
}