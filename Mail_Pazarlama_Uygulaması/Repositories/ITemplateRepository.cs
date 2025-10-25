using Mail_Pazarlama_Uygulaması.Models;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public interface ITemplateRepository
    {
        Task<Templates?> GetByIdAsync(int id);
        Task<List<Templates>> GetByUserIdAsync(int userId);
        Task<List<Templates>> GetAllAsync();
        Task<Templates> AddAsync(Templates template);
        Task<Templates> UpdateAsync(Templates template);
        Task DeleteAsync(int id);
        Task<bool> HasSentEmailAsync(int templateId);
    }
}