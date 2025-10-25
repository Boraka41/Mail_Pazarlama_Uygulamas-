using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mail_Pazarlama_Uygulaması.Models;

public class MailSendings
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public Users? User { get; set; }

    [Required]
    public int SubscriberId { get; set; }

    [ForeignKey(nameof(SubscriberId))]
    public Subscribers? Subscriber { get; set; }

    [Required]
    public int TemplateId { get; set; }

    [ForeignKey(nameof(TemplateId))]
    public Templates? Template { get; set; }

    [Required]
    public MailStatus Status { get; set; } = MailStatus.Pending;

    public string? ErrorMessage { get; set; }

    public DateTime SentAt { get; set; } = DateTime.Now;

    public DateTime? DeliveredAt { get; set; }
}

public enum MailStatus
{
    Pending = 0,    
    Success = 1,    
    Failed = 2      
}
