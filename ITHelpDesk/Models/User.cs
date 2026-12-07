using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITHelpDesk.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120)]
    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(150)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(255)]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required.")]
    [StringLength(100)]
    [Column("department")]
    public string Department { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Column("role")]
    public string Role { get; set; } = "Requester";

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ItPersonnel? TechnicianProfile { get; set; }
    public ICollection<SupportTicket> SubmittedTickets { get; set; } = new List<SupportTicket>();
    public ICollection<TicketUpdate> TicketUpdates { get; set; } = new List<TicketUpdate>();
}