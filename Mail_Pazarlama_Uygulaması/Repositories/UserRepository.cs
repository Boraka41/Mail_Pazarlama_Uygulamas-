using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Users?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<Users?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<List<Users>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<Users> AddAsync(Users user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Users> UpdateAsync(Users user)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("💾 USER REPOSITORY - UPDATE START");
            Console.WriteLine("📥 User ID: " + user.Id);
            Console.WriteLine("📧 Email: " + user.Email);
            Console.WriteLine("✅ IsActive NEW: " + user.IsActive);
            Console.WriteLine("📧 IsEmailVerified NEW: " + user.IsEmailVerified);
            Console.WriteLine("🔑 ActivationToken NEW: " + (user.ActivationToken ?? "NULL"));
            
            var existingUser = await _context.Users.FindAsync(user.Id);
            
            if (existingUser == null)
            {
                throw new ArgumentException("Kullanıcı bulunamadı!");
            }

            Console.WriteLine("🔓 IsActive BEFORE: " + existingUser.IsActive);
            Console.WriteLine("📧 IsEmailVerified BEFORE: " + existingUser.IsEmailVerified);

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.IsActive = user.IsActive;
            existingUser.IsEmailVerified = user.IsEmailVerified;
            existingUser.ActivationToken = user.ActivationToken;
            existingUser.UpdatedAt = user.UpdatedAt;
            
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                existingUser.PasswordHash = user.PasswordHash;
            }

            Console.WriteLine("========================================");
            
            var savedCount = await _context.SaveChangesAsync();
            
            Console.WriteLine(" SaveChanges Result: " + savedCount + " rows affected");
            Console.WriteLine(" IsActive AFTER SAVE: " + existingUser.IsActive);
            Console.WriteLine("========================================");

            return existingUser;
        }

        public async Task DeleteAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<Users?> GetByActivationTokenAsync(string token)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.ActivationToken == token);
        }
        
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLower();
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == normalizedEmail);
        }
    }
}
