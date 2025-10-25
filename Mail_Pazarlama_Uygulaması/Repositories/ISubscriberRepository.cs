using Mail_Pazarlama_Uygulaması.Models;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public interface ISubscriberRepository
    {
        Task<Subscribers?> GetByIdAsync(int id);
        Task<List<Subscribers>> GetByUserIdAsync(int userId);
        Task<Subscribers?> GetByEmailAndUserIdAsync(string email, int userId);
        Task<List<Subscribers>> GetAllAsync();
        Task<Subscribers> AddAsync(Subscribers subscriber);
        Task<Subscribers> UpdateAsync(Subscribers subscriber);
        Task DeleteAsync(int id);
    }
}