using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITHelpDesk.Models;

[Table("ticket_updates")]
public class TicketUpdate
{
    [Key]
    [Column("update_id")]
    public int UpdateId { get; set; }

    [Required]
    [Column("ticket_id")]
    public int TicketId { get; set; }

    [Required]
    [Column("author_user_id")]
    public int AuthorUserId { get; set; }

    [Required]
    [StringLength(30)]
    [Column("update_type")]
    public string UpdateType { get; set; } = "Comment";

    [Required(ErrorMessage = "Update notes cannot be empty.")]
    [Column("notes")]
    public string Notes { get; set; } = string.Empty;

    [Column("is_internal_note")]
    public bool IsInternalNote { get; set; } = false;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey("TicketId")]
    public SupportTicket? Ticket { get; set; }

    [ForeignKey("AuthorUserId")]
    public User? Author { get; set; }
}