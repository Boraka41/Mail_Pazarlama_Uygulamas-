using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public class TemplateRepository : ITemplateRepository
    {
        private readonly AppDbContext _context;

        public TemplateRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Templates?> GetByIdAsync(int id)
        {
            return await _context.Templates
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<Templates>> GetByUserIdAsync(int userId)
        {
            return await _context.Templates
                .Include(t => t.User)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Templates>> GetAllAsync()
        {
            return await _context.Templates
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<Templates> AddAsync(Templates template)
        {
            _context.Templates.Add(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<Templates> UpdateAsync(Templates template)
        {
            _context.Templates.Update(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task DeleteAsync(int id)
        {
            var template = await GetByIdAsync(id);
            if (template != null)
            {
                _context.Templates.Remove(template);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasSentEmailAsync(int templateId)
        {
            var template = await GetByIdAsync(templateId);
            return template?.HasSentEmail ?? false;
        }
    }
}
