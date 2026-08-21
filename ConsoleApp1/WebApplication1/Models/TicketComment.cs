using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;
using WebApplication1.Models;

[Table("TicketComments")]
public class TicketComment
{
    [Key]
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int? EmployeeId { get; set; }
    [Required]
    public string Comment { get; set; } = string.Empty;
    [Required]
    public string CreatedAt { get; set; } = string.Empty;
    public int IsInternal { get; set; } = 0;

    [ForeignKey(nameof(TicketId))]
    public Ticket Ticket { get; set; } = null!;

    [ForeignKey(nameof(EmployeeId))]
    public Employee? Employee { get; set; }
}