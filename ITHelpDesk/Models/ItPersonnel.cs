using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITHelpDesk.Models;

[Table("it_personnel")]
public class ItPersonnel
{
    [Key]
    [Column("technician_id")]
    public int TechnicianId { get; set; }

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Specialization is required.")]
    [StringLength(100)]
    [Column("specialization")]
    public string Specialization { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Column("availability_status")]
    public string AvailabilityStatus { get; set; } = "Available";

    [Range(1, 50)]
    [Column("max_active_tickets")]
    public int MaxActiveTickets { get; set; } = 5;

    [ForeignKey("UserId")]
    public User? User { get; set; }

    public ICollection<SupportTicket> AssignedTickets { get; set; } = new List<SupportTicket>();
}