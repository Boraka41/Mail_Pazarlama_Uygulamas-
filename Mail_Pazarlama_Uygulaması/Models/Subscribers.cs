using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mail_Pazarlama_Uygulaması.Models;

public class Subscribers
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime SubscribeAt { get; set; } = DateTime.Now;

    public bool HasSentEmail { get; set; } = false;

    public DateTime? LastEmailSentAt { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public Users? User { get; set; }  

    public ICollection<MailSendings>? MailSendings { get; set; }
}