using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;
using System.Net;
using System.Net.Mail;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class MailSendingService
    {
        private readonly IMailSendingRepository _mailSendingRepository;
        private readonly ISubscriberRepository _subscriberRepository;
        private readonly ITemplateRepository _templateRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MailSendingService> _logger;

        public MailSendingService(
            IMailSendingRepository mailSendingRepository,
            ISubscriberRepository subscriberRepository,
            ITemplateRepository templateRepository,
            IConfiguration configuration,
            ILogger<MailSendingService> logger)
        {
            _mailSendingRepository = mailSendingRepository;
            _subscriberRepository = subscriberRepository;
            _templateRepository = templateRepository;
            _configuration = configuration;
            _logger = logger;
        }

        // Toplu mail gönderimi (Asenkron + Timeout)
        public async Task<Dictionary<int, (bool Success, string Message)>> SendBulkEmailAsync(
            int userId, 
            List<int> subscriberIds, 
            int templateId)
        {
            var results = new Dictionary<int, (bool Success, string Message)>();

            // Şablonu getir ve doğrula
            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.UserId != userId)
            {
                throw new ArgumentException("Geçersiz şablon seçimi!");
            }

            if (!template.IsActive)
            {
                throw new InvalidOperationException("Pasif şablon kullanılamaz!");
            }

            _logger.LogInformation($" Bulk email sending started: {subscriberIds.Count} subscribers");

            // Paralel gönderim (max 5 eşzamanlı)
            var semaphore = new SemaphoreSlim(5);
            var tasks = subscriberIds.Select(async subscriberId =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var result = await SendSingleEmailAsync(userId, subscriberId, templateId, template.HtmlContent, template.Title);
                    lock (results)
                    {
                        results[subscriberId] = result;
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);

            // Şablon kullanım işaretle
            if (results.Any(r => r.Value.Success))
            {
                template.HasSentEmail = true;
                template.UpdatedAt = DateTime.Now;
                await _templateRepository.UpdateAsync(template);
            }

            _logger.LogInformation($" Bulk email completed: Success={results.Count(r => r.Value.Success)}, Failed={results.Count(r => !r.Value.Success)}");

            return results;
        }

        private async Task<(bool Success, string Message)> SendSingleEmailAsync(
            int userId, 
            int subscriberId, 
            int templateId, 
            string htmlContent,
            string subject)
        {
            var mailSending = new MailSendings
            {
                UserId = userId,
                SubscriberId = subscriberId,
                TemplateId = templateId,
                Status = MailStatus.Pending,
                SentAt = DateTime.Now
            };

            try
            {
                // Abone bilgileri
                var subscriber = await _subscriberRepository.GetByIdAsync(subscriberId);
                if (subscriber == null)
                {
                    throw new Exception("Abone bulunamadı!");
                }

                // SMTP ayarları
                var smtpHost = _configuration["EmailSettings:SmtpHost"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
                var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                var fromEmail = _configuration["EmailSettings:FromEmail"];
                var fromName = _configuration["EmailSettings:FromName"];

                if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
                {
                    throw new InvalidOperationException("SMTP ayarları eksik!");
                }

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    EnableSsl = true,
                    Timeout = 30000 
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail ?? smtpUsername, fromName ?? "Mail Pazarlama"),
                    Subject = subject,
                    Body = htmlContent,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(subscriber.Email);

                // Asenkron gönderim 
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                await client.SendMailAsync(mailMessage, cts.Token);

                mailSending.Status = MailStatus.Success;
                mailSending.DeliveredAt = DateTime.Now;
                await _mailSendingRepository.AddAsync(mailSending);

                subscriber.HasSentEmail = true;
                subscriber.LastEmailSentAt = DateTime.Now;
                await _subscriberRepository.UpdateAsync(subscriber);

                _logger.LogInformation($" Mail sent: {subscriber.Email}");
                return (true, "Başarıyla gönderildi");
            }
            catch (SmtpException smtpEx)
            {
                mailSending.Status = MailStatus.Failed;
                mailSending.ErrorMessage = $"SMTP Hatası: {smtpEx.StatusCode} - {smtpEx.Message}";
                await _mailSendingRepository.AddAsync(mailSending);

                _logger.LogError($" SMTP Error: {smtpEx.Message}");
                return (false, mailSending.ErrorMessage);
            }
            catch (TaskCanceledException)
            {
                mailSending.Status = MailStatus.Failed;
                mailSending.ErrorMessage = "Zaman aşımı (30 saniye)";
                await _mailSendingRepository.AddAsync(mailSending);

                _logger.LogError(" Timeout: 30 seconds exceeded");
                return (false, mailSending.ErrorMessage);
            }
            catch (Exception ex)
            {
                mailSending.Status = MailStatus.Failed;
                mailSending.ErrorMessage = ex.Message;
                await _mailSendingRepository.AddAsync(mailSending);

                _logger.LogError($" Error: {ex.Message}");
                return (false, ex.Message);
            }
        }

        /// Gönderim loglarını getir
        public async Task<List<MailSendings>> GetSendingLogsAsync(int userId)
        {
            return await _mailSendingRepository.GetByUserIdAsync(userId);
        }

        /// Abone bazında gönderim geçmişi
        public async Task<List<MailSendings>> GetSubscriberHistoryAsync(int subscriberId)
        {
            return await _mailSendingRepository.GetBySubscriberIdAsync(subscriberId);
        }

        public async Task<MailSendings?> GetMailSendingByIdAsync(int id)
        {
            return await _mailSendingRepository.GetByIdAsync(id);
        }
        
        /// Şablon bazında gönderim geçmişi
        public async Task<List<MailSendings>> GetTemplateHistoryAsync(int templateId)
        {
            return await _mailSendingRepository.GetByTemplateIdAsync(templateId);
        }
    }
}
