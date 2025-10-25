using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Data;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(AppDbContext context, IPasswordHasher<Admins> passwordHasher)
    {
        if (!await context.Admins.AnyAsync())
        {
            var admin = new Admins
            {
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@mailpazarlama.com",
                IsActive = true,
                Role = "SuperAdmin",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin123!");

            context.Admins.Add(admin);  
            await context.SaveChangesAsync();
        }
    }
}