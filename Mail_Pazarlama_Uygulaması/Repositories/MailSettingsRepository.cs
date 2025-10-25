using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public class MailSettingsRepository : BaseRepository<MailSettings>, IMailSettingsRepository
    {
        public MailSettingsRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<MailSettings?> GetActiveSettingsAsync()
        {
            return await _context.MailSettings
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.UpdatedAt ?? s.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CreateOrUpdateAsync(MailSettings settings)
        {
            try
            {
                var existing = await GetActiveSettingsAsync();

                if (existing != null)
                {
                    existing.SmtpServer = settings.SmtpServer;
                    existing.Port = settings.Port;
                    existing.UseSSL = settings.UseSSL;
                    existing.Email = settings.Email;
                    existing.Password = settings.Password;
                    existing.SenderName = settings.SenderName;
                    existing.UpdatedAt = DateTime.Now;

                    _context.MailSettings.Update(existing);
                }
                else
                {
                    settings.CreatedAt = DateTime.Now;
                    settings.IsActive = true;
                    await _context.MailSettings.AddAsync(settings);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}