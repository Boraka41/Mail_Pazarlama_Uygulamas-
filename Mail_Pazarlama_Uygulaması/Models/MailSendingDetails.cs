using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mail_Pazarlama_Uygulaması.Models;

public class MailSendingDetails
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Template")]
    public int TemplateId { get; set; }
    public Templates Template { get; set; } = null!;

    [ForeignKey("Subscriber")]
    public int SubscriberId { get; set; }
    public Subscribers Subscriber { get; set; } = null!;

    public DateTime SentAt { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending,Success,Failed";
    
}