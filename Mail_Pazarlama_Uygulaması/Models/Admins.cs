using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Models;

[Index(nameof(Email), IsUnique = true)]
public class Admins
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    [StringLength(50)]
    public string Role { get; set; } = "Admin"; 

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation Properties
    public string FullName => $"{FirstName} {LastName}";
}