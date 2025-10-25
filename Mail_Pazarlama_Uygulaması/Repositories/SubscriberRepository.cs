using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public class SubscriberRepository : ISubscriberRepository
    {
        private readonly AppDbContext _context;

        public SubscriberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Subscribers?> GetByIdAsync(int id)
        {
            return await _context.Subscribers
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Subscribers>> GetByUserIdAsync(int userId)
        {
            return await _context.Subscribers
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SubscribeAt)
                .ToListAsync();
        }

        public async Task<Subscribers?> GetByEmailAndUserIdAsync(string email, int userId)
        {
            return await _context.Subscribers
                .FirstOrDefaultAsync(s => 
                    s.Email.ToLower() == email.ToLower() && 
                    s.UserId == userId);
        }

        public async Task<List<Subscribers>> GetAllAsync()
        {
            return await _context.Subscribers
                .Include(s => s.User)
                .OrderByDescending(s => s.SubscribeAt)
                .ToListAsync();
        }

        public async Task<Subscribers> AddAsync(Subscribers subscriber)
        {
            _context.Subscribers.Add(subscriber);
            await _context.SaveChangesAsync();
            return subscriber;
        }

        public async Task<Subscribers> UpdateAsync(Subscribers subscriber)
        {
            _context.Subscribers.Update(subscriber);
            await _context.SaveChangesAsync();
            return subscriber;
        }

        public async Task DeleteAsync(int id)
        {
            var subscriber = await GetByIdAsync(id);
            if (subscriber != null)
            {
                _context.Subscribers.Remove(subscriber);
                await _context.SaveChangesAsync();
            }
        }
    }
}
