using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Models;

[Index(nameof(Email), IsUnique = true)]
public class Users
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = false; 
    
    [StringLength(500)]
    public string? ActivationToken { get; set; }

    public bool IsEmailVerified { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public ICollection<Templates>? Templates { get; set; }
    public ICollection<Subscribers>? Subscribers { get; set; }
    public ICollection<MailSendings>? MailSendings { get; set; }
}