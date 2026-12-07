using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITHelpDesk.Models;

[Table("support_tickets")]
public class SupportTicket
{
    [Key]
    [Column("ticket_id")]
    public int TicketId { get; set; }

    [Required]
    [StringLength(30)]
    [Column("ticket_number")]
    public string TicketNumber { get; set; } = string.Empty;

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Column("category_id")]
    public int CategoryId { get; set; }

    [Column("assigned_technician_id")]
    public int? AssignedTechnicianId { get; set; }

    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(180)]
    [Column("subject")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe the issue.")]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Column("priority")]
    public string Priority { get; set; } = "Medium";

    [Required]
    [StringLength(20)]
    [Column("status")]
    public string Status { get; set; } = "Open";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [Column("resolved_at")]
    public DateTime? ResolvedAt { get; set; }

    [ForeignKey("UserId")]
    public User? Requester { get; set; }

    [ForeignKey("CategoryId")]
    public TicketCategory? Category { get; set; }

    [ForeignKey("AssignedTechnicianId")]
    public ItPersonnel? AssignedTechnician { get; set; }

    public ICollection<TicketUpdate> Updates { get; set; } = new List<TicketUpdate>();
}