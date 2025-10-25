using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mail_Pazarlama_Uygulaması.Models
{
    [Table("mail_settings")]
    public class MailSettings
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mail sunucusu adresi zorunludur")]
        [Column("smtp_server")]
        [StringLength(255)]
        public string SmtpServer { get; set; } = string.Empty;

        [Required(ErrorMessage = "SMTP port numarası zorunludur")]
        [Column("port")]
        [Range(1, 65535, ErrorMessage = "Port numarası 1-65535 arasında olmalıdır")]
        public int Port { get; set; } = 587;

        [Column("use_ssl")]
        public bool UseSSL { get; set; } = true;

        [Required(ErrorMessage = "Mail adresi zorunludur")]
        [Column("email")]
        [StringLength(255)]
        [EmailAddress(ErrorMessage = "Geçerli bir mail adresi giriniz")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola zorunludur")]
        [Column("password")]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Column("sender_name")]
        [StringLength(255)]
        public string SenderName { get; set; } = string.Empty;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}