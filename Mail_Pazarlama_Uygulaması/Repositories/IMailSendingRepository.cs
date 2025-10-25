using Mail_Pazarlama_Uygulaması.Models;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public interface IMailSendingRepository
    {
        Task<MailSendings> AddAsync(MailSendings mailSending);
        Task<List<MailSendings>> GetByUserIdAsync(int userId);
        Task<List<MailSendings>> GetBySubscriberIdAsync(int subscriberId);
        Task<List<MailSendings>> GetByTemplateIdAsync(int templateId);
        Task<MailSendings?> GetByIdAsync(int id);
    }
}