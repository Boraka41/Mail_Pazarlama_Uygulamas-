using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class StatisticsService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StatisticsService> _logger;

        public StatisticsService(
            AppDbContext context,
            ILogger<StatisticsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DashboardStatistics> GetDashboardStatisticsAsync(int userId)
        {
            _logger.LogInformation($"   ===== GetDashboardStatistics BAŞLADI =====");
            _logger.LogInformation($"   UserId: {userId}");

            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                _logger.LogInformation($"   DB Bağlantı: {(canConnect ? " OK" : " FAIL")}");
                
                if (!canConnect)
                {
                    throw new Exception("Veritabanı bağlantısı kurulamadı!");
                }

                var statistics = new DashboardStatistics();

                _logger.LogInformation("   🔍 Abone sayısı sorgulanıyor...");
                
                var allSubscribers = await _context.Subscribers
                    .Where(s => s.UserId == userId)
                    .ToListAsync();
                
                _logger.LogInformation($"   📋 Toplam kayıt (tüm): {allSubscribers.Count}");
                
                statistics.TotalSubscribers = allSubscribers.Count(s => s.IsActive);
                
                _logger.LogInformation($"   ✅ Aktif abone: {statistics.TotalSubscribers}");
                
                foreach (var sub in allSubscribers.Take(5))
                {
                    _logger.LogInformation($"      - ID:{sub.Id}, Email:{sub.Email}, Active:{sub.IsActive}, UserId:{sub.UserId}");
                }

                _logger.LogInformation("   🔍 Şablon sayısı sorgulanıyor...");
                
                var allTemplates = await _context.Templates
                    .Where(t => t.UserId == userId)
                    .ToListAsync();
                
                _logger.LogInformation($"   📋 Toplam kayıt (tüm): {allTemplates.Count}");
                
                statistics.TotalTemplates = allTemplates.Count(t => t.IsActive);
                
                _logger.LogInformation($"   ✅ Aktif şablon: {statistics.TotalTemplates}");
                
                foreach (var temp in allTemplates.Take(5))
                {
                    _logger.LogInformation($"      - ID:{temp.Id}, Name:{temp.Title}, Active:{temp.IsActive}, UserId:{temp.UserId}");
                }

                // ✅ MAİL İSTATİSTİKLERİ
                _logger.LogInformation("   🔍 Mail istatistikleri sorgulanıyor...");
                
                var mailStats = await _context.MailSendings
                    .Include(m => m.Template)
                    .Where(m => m.Template.UserId == userId)
                    .GroupBy(m => m.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToListAsync();

                statistics.TotalSentEmails = mailStats.Sum(s => s.Count);
                statistics.SuccessfulEmails = mailStats
                    .FirstOrDefault(s => s.Status == MailStatus.Success)?.Count ?? 0;
                statistics.FailedEmails = mailStats
                    .FirstOrDefault(s => s.Status == MailStatus.Failed)?.Count ?? 0;
                statistics.PendingEmails = mailStats
                    .FirstOrDefault(s => s.Status == MailStatus.Pending)?.Count ?? 0;

                _logger.LogInformation($"   ✅ Toplam Mail: {statistics.TotalSentEmails}");
                _logger.LogInformation($"   ✅ Başarılı: {statistics.SuccessfulEmails}");
                _logger.LogInformation($"   ✅ Başarısız: {statistics.FailedEmails}");

                if (statistics.TotalSentEmails > 0)
                {
                    statistics.SuccessRate = Math.Round(
                        (double)statistics.SuccessfulEmails / statistics.TotalSentEmails * 100, 
                        2
                    );
                }

                _logger.LogInformation($"📊 ===== İSTATİSTİKLER TAMAMLANDI =====");
                _logger.LogInformation($"   Aboneler: {statistics.TotalSubscribers}");
                _logger.LogInformation($"   Şablonlar: {statistics.TotalTemplates}");
                _logger.LogInformation($"   Mailler: {statistics.TotalSentEmails}");
                _logger.LogInformation($"   Başarı Oranı: %{statistics.SuccessRate}");

                return statistics;
            }
            catch (Exception ex)
            {
                _logger.LogError($"   GetDashboardStatistics HATASI!");
                _logger.LogError($"   Message: {ex.Message}");
                _logger.LogError($"   StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"   InnerException: {ex.InnerException.Message}");
                }
                throw;
            }
        }
    }
}
