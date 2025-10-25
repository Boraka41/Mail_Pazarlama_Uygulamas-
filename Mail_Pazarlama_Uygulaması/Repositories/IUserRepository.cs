using Mail_Pazarlama_Uygulaması.Models;

namespace Mail_Pazarlama_Uygulaması.Repositories
{
    public interface IUserRepository
    {
        Task<Users?> GetByIdAsync(int id);
        Task<Users?> GetByEmailAsync(string email);
        Task<List<Users>> GetAllAsync();
        Task<Users> AddAsync(Users user);
        Task<Users> UpdateAsync(Users user);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task<Users?> GetByActivationTokenAsync(string token);
        Task<bool> ExistsByEmailAsync(string email);

    }
}