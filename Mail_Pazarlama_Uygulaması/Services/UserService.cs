using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mail_Pazarlama_Uygulaması.Requests;
using System.Linq;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<Users> _passwordHasher = new();
        private readonly EmailService _emailService;

        public UserService(IUserRepository userRepository, EmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        /// Kullanıcı ID'sine göre getir
        public async Task<Users?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        /// E-posta ile kullanıcı getir
        public async Task<Users?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        /// Tüm kullanıcıları getir
        public async Task<List<Users>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        /// Yeni kullanıcı oluştur
        public async Task<Users> CreateUserAsync(Users user, string password)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return await _userRepository.AddAsync(user);
        }

        /// Kullanıcı kaydını gerçekleştir
        public async Task<Users> RegisterUserAsync(RegisterRequest registerRequest)
        {
            if (registerRequest.Password != registerRequest.ConfirmPassword)
            {
                throw new ArgumentException("Şifreler uyuşmuyor.");
            }

            if (await _userRepository.EmailExistsAsync(registerRequest.Email))
            {
                throw new ArgumentException("Bu e-posta adresi zaten kullanılıyor.");
            }

            var activationToken = Guid.NewGuid().ToString("N"); //Token Oluşturma

            var user = new Users
            {
                FirstName = registerRequest.FirstName,
                LastName = registerRequest.LastName,
                Email = registerRequest.Email,
                IsActive = false,             
                IsEmailVerified = false,      
                ActivationToken = activationToken, 
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Şifreyi hashle ve kullanıcıyı oluştur
            var createdUser = await CreateUserAsync(user, registerRequest.Password);

            // ✅ Güvenli aktivasyon linki (artık token string)
            var confirmationLink = $"http://localhost:5151/auth/verify-email?token={activationToken}";
            
            var emailBody = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
                        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
                        .button {{ display: inline-block; background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); color: white; padding: 15px 30px; text-decoration: none; border-radius: 5px; margin: 20px 0; font-weight: bold; }}
                        .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>🎉 Hoş Geldiniz!</h1>
                        </div>
                        <div class='content'>
                            <h2>Merhaba {user.FirstName},</h2>
                            <p>Mail Pazarlama Uygulaması'na kayıt olduğunuz için teşekkür ederiz!</p>
                            <p>Hesabınızı aktif etmek için aşağıdaki butona tıklayın:</p>
                            
                            <div style='text-align: center;'>
                                <a href='{confirmationLink}' class='button'>
                                    ✨ Hesabımı Aktif Et
                                </a>
                            </div>

                            <p>Eğer buton çalışmıyorsa, aşağıdaki linki tarayıcınıza kopyalayın:</p>
                            <p style='word-break: break-all; background: #fff; padding: 10px; border: 1px solid #ddd;'>
                                {confirmationLink}
                            </p>
                        </div>
                        <div class='footer'>
                            <p>Bu otomatik bir e-postadır, lütfen yanıtlamayın.</p>
                            <p>© 2025 Mail Pazarlama Uygulaması. Tüm hakları saklıdır.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

            try
            {
                await _emailService.SendEmailAsync(user.Email, "Hesabınızı Onaylayın", emailBody);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"E-posta gönderme hatası: {ex.Message}");
            }

            return createdUser;
        }
        
        /// ✅ Token ile email doğrulama
        public async Task<Users> VerifyEmailByTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new ArgumentException("Token boş olamaz!");
            }

            var user = await _userRepository.GetByActivationTokenAsync(token);

            if (user == null)
            {
                Console.WriteLine("Token bulunamadı!");
                throw new ArgumentException("Geçersiz veya süresi dolmuş doğrulama linki!");
            }
            
            if (user.IsEmailVerified)
            {
                Console.WriteLine("⚠️ Already verified!");
                return user;
            }

            user.IsEmailVerified = true;
            user.IsActive = true;
            user.ActivationToken = null;
            user.UpdatedAt = DateTime.Now;
            
            var updatedUser = await _userRepository.UpdateAsync(user);

            return updatedUser;
        }
        
        /// Kullanıcıyı güncelle
        public async Task<Users> UpdateUserAsync(Users user, string? newPassword = null)
        {
            var existingUser = await _userRepository.GetByIdAsync(user.Id);
            if (existingUser == null)
                throw new ArgumentException($"User with ID {user.Id} not found.");
            
            if (!string.Equals(existingUser.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (await _userRepository.EmailExistsAsync(user.Email))
                    throw new ArgumentException("Bu e-posta adresi başka bir kullanıcı tarafından kullanılmaktadır.");
            }
            
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.UpdatedAt = DateTime.Now;

            if (!string.IsNullOrEmpty(newPassword))
            {
                existingUser.PasswordHash = _passwordHasher.HashPassword(existingUser, newPassword);
            }

            return await _userRepository.UpdateAsync(existingUser);
        }

        /// Kullanıcıyı sil
        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
        }

        /// Şifreyi doğrula
        public bool VerifyPassword(Users user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success;
        }
        
        /// Kullanıcı şifresini güncelle (Identity PasswordHasher ile)
        public async Task UpdateUserPasswordAsync(int userId, string newPassword)
        {
            var user = await GetUserByIdAsync(userId);
    
            if (user == null)
            {
                throw new ArgumentException("Kullanıcı bulunamadı");
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.UpdatedAt = DateTime.Now;
            
            await _userRepository.UpdateAsync(user);
        }
    }
}
