using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public class MailSendingRepository : IMailSendingRepository
    {
        private readonly AppDbContext _context;

        public MailSendingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MailSendings> AddAsync(MailSendings mailSending)
        {
            _context.MailSendings.Add(mailSending);
            await _context.SaveChangesAsync();
            return mailSending;
        }

        public async Task<MailSendings?> GetByIdAsync(int id)
        {
            return await _context.MailSendings
                .Include(m => m.User)
                .Include(m => m.Subscriber)
                .Include(m => m.Template)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MailSendings>> GetByUserIdAsync(int userId)
        {
            return await _context.MailSendings
                .Include(m => m.Subscriber)
                .Include(m => m.Template)
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<MailSendings>> GetBySubscriberIdAsync(int subscriberId)
        {
            return await _context.MailSendings
                .Include(m => m.Template)
                .Where(m => m.SubscriberId == subscriberId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<MailSendings>> GetByTemplateIdAsync(int templateId)
        {
            return await _context.MailSendings
                .Include(m => m.Subscriber)
                .Where(m => m.TemplateId == templateId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }
    }
}