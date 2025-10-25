using Microsoft.EntityFrameworkCore;
using Mail_Pazarlama_Uygulaması.Models;
using System.Security.Cryptography;
using System.Text;

namespace Mail_Pazarlama_Uygulaması.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<Templates> Templates { get; set; } = null!;
        public DbSet<Subscribers> Subscribers { get; set; } = null!;
        public DbSet<MailSendings> MailSendings { get; set; } = null!;
        public DbSet<MailSettings> MailSettings { get; set; } = null!;
        public DbSet<Admins> Admins { get; set; } = null!; 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admins>().HasData(
                new Admins
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@admin.com",
                    PasswordHash = HashPassword("admin123"),
                    IsActive = true,
                    Role = "SuperAdmin",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                }
            );
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}