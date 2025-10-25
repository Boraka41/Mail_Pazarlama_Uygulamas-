using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;
using Mail_Pazarlama_Uygulaması.Requests;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class SubscriberService
    {
        private readonly ISubscriberRepository _subscriberRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<SubscriberService> _logger;

        public SubscriberService(
            ISubscriberRepository subscriberRepository,
            IUserRepository userRepository,
            ILogger<SubscriberService> logger)
        {
            _subscriberRepository = subscriberRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        /// Kullanıcıya ait tüm aboneleri getir
        public async Task<List<Subscribers>> GetSubscribersByUserIdAsync(int userId)
        {
            try
            {
                _logger.LogInformation(" Aboneler getiriliyor - UserId: {UserId}", userId);
                return await _subscriberRepository.GetByUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Aboneler getirilemedi - UserId: {UserId}", userId);
                throw;
            }
        }

        /// Abone ara (email veya tarih)
        public async Task<List<Subscribers>> SearchSubscribersAsync(
            int userId,
            string? searchTerm = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            try
            {
                _logger.LogInformation(" Abone araması - UserId: {UserId}, SearchTerm: {SearchTerm}", 
                    userId, searchTerm ?? "Yok");

                var subscribers = await _subscriberRepository.GetByUserIdAsync(userId);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var searchLower = searchTerm.Trim().ToLower();
                    subscribers = subscribers
                        .Where(s => s.Email.ToLower().Contains(searchLower))
                        .ToList();
                }

                if (startDate.HasValue)
                {
                    var startOfDay = startDate.Value.Date;
                    subscribers = subscribers
                        .Where(s => s.SubscribeAt >= startOfDay)
                        .ToList();
                }

                if (endDate.HasValue)
                {
                    var endOfDay = endDate.Value.Date.AddDays(1).AddSeconds(-1);
                    subscribers = subscribers
                        .Where(s => s.SubscribeAt <= endOfDay)
                        .ToList();
                }

                var result = subscribers.OrderByDescending(s => s.SubscribeAt).ToList();
                
                _logger.LogInformation(" Abone araması tamamlandı - Sonuç: {Count} kayıt", result.Count);
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Abone araması hatası - UserId: {UserId}", userId);
                throw;
            }
        }

        /// Yeni abone ekle (User kontrolü ile)
        public async Task<Subscribers> AddSubscriberAsync(int userId, string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    throw new ArgumentException("E-posta adresi boş olamaz!");
                }

                if (!IsValidEmail(email))
                {
                    throw new ArgumentException("Geçersiz e-posta formatı!");
                }

                var normalizedEmail = email.Trim().ToLower();

                var userExists = await _userRepository.EmailExistsAsync(normalizedEmail);
                
                if (!userExists)
                {
                    _logger.LogWarning("️ Kullanıcı hesabı bulunamadı: {Email}", normalizedEmail);
                    throw new ArgumentException(
                        $" {email} adresine sahip bir kullanıcı hesabı bulunamadı! Önce kayıt olmalısınız.");
                }

                var existingSubscriber = await _subscriberRepository
                    .GetByEmailAndUserIdAsync(normalizedEmail, userId);

                if (existingSubscriber != null)
                {
                    throw new ArgumentException("Bu e-posta adresi zaten abone listesinde kayıtlı!");
                }

                var subscriber = new Subscribers
                {
                    Email = normalizedEmail,
                    UserId = userId,
                    SubscribeAt = DateTime.Now,
                    HasSentEmail = false
                };

                var createdSubscriber = await _subscriberRepository.AddAsync(subscriber);

                _logger.LogInformation(" Abone eklendi: {Email} - UserId: {UserId}", 
                    normalizedEmail, userId);

                return createdSubscriber;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Abone ekleme hatası: {Email}", email);
                throw;
            }
        }

        /// Abone sil
        public async Task DeleteSubscriberAsync(int subscriberId, int userId)
        {
            try
            {
                var subscriber = await _subscriberRepository.GetByIdAsync(subscriberId);

                if (subscriber == null)
                {
                    throw new ArgumentException("Abone bulunamadı!");
                }

                if (subscriber.UserId != userId)
                {
                    _logger.LogWarning("️ Yetkisiz silme denemesi - SubscriberId: {SubscriberId}, UserId: {UserId}", 
                        subscriberId, userId);
                    throw new UnauthorizedAccessException("Bu aboneyi silme yetkiniz yok!");
                }

                if (subscriber.HasSentEmail)
                {
                    throw new InvalidOperationException(
                        "Bu aboneye mail gönderildiği için silinemez!");
                }

                await _subscriberRepository.DeleteAsync(subscriberId);

                _logger.LogInformation(" Abone silindi: {Email} - UserId: {UserId}", 
                    subscriber.Email, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Abone silme hatası - SubscriberId: {SubscriberId}", subscriberId);
                throw;
            }
        }

        /// Abone detayı getir
        public async Task<Subscribers?> GetSubscriberByIdAsync(int subscriberId, int userId)
        {
            try
            {
                var subscriber = await _subscriberRepository.GetByIdAsync(subscriberId);

                if (subscriber != null && subscriber.UserId != userId)
                {
                    _logger.LogWarning("️ Yetkisiz erişim denemesi - SubscriberId: {SubscriberId}, UserId: {UserId}", 
                        subscriberId, userId);
                    throw new UnauthorizedAccessException("Bu aboneye erişim yetkiniz yok!");
                }

                return subscriber;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Abone detayı getirme hatası - SubscriberId: {SubscriberId}", 
                    subscriberId);
                throw;
            }
        }

        /// Aboneye mail gönderildi işaretle
        public async Task MarkEmailSentAsync(int subscriberId)
        {
            try
            {
                var subscriber = await _subscriberRepository.GetByIdAsync(subscriberId);

                if (subscriber != null)
                {
                    subscriber.HasSentEmail = true;
                    subscriber.LastEmailSentAt = DateTime.Now;
                    await _subscriberRepository.UpdateAsync(subscriber);

                    _logger.LogInformation(" Mail gönderim işareti eklendi: {Email}", 
                        subscriber.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Mail gönderim işaretleme hatası - SubscriberId: {SubscriberId}", 
                    subscriberId);
                throw;
            }
        }

        /// Kullanıcı istatistiklerini getir
        public async Task<SubscriberStatsDto> GetSubscriberStatsAsync(int userId)
        {
            try
            {
                var subscribers = await _subscriberRepository.GetByUserIdAsync(userId);

                var stats = new SubscriberStatsDto()
                {
                    TotalSubscribers = subscribers.Count,
                    SentEmailCount = subscribers.Count(s => s.HasSentEmail),
                    NotSentEmailCount = subscribers.Count(s => !s.HasSentEmail)
                };

                _logger.LogInformation("📊 İstatistikler - UserId: {UserId}, Toplam: {Total}", 
                    userId, stats.TotalSubscribers);

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " İstatistik hatası - UserId: {UserId}", userId);
                throw;
            }
        }

        /// Email validasyonu 
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
    
}
