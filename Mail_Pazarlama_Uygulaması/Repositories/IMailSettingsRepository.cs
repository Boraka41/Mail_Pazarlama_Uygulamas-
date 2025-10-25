using Mail_Pazarlama_Uygulaması.Models;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public interface IMailSettingsRepository : IBaseRepository<MailSettings>
    {
        Task<MailSettings?> GetActiveSettingsAsync();
        Task<bool> CreateOrUpdateAsync(MailSettings settings);
    }
}