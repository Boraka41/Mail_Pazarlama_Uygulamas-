using System.Net;
using System.Net.Mail;
using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IMailSettingsRepository _mailSettingsRepository;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration configuration,
            IMailSettingsRepository mailSettingsRepository,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _mailSettingsRepository = mailSettingsRepository;
            _logger = logger;
        }

        /// Önce veritabanından, yoksa appsettings.json'dan mail ayarlarını alır
        private async Task<(string smtpHost, int smtpPort, string username, string password, string fromEmail, string fromName)> GetMailSettingsAsync()
        {
            try
            {
                var dbSettings = await _mailSettingsRepository.GetActiveSettingsAsync();
                
                if (dbSettings != null)
                {
                    _logger.LogInformation("    Mail settings loaded from DATABASE");
                    _logger.LogInformation($"   SmtpServer: {dbSettings.SmtpServer}");
                    _logger.LogInformation($"   Port: {dbSettings.Port}");
                    _logger.LogInformation($"   Email: {dbSettings.Email}");
                    _logger.LogInformation($"   SenderName: {dbSettings.SenderName}");
                    
                    return (
                        dbSettings.SmtpServer,
                        dbSettings.Port,
                        dbSettings.Email,
                        dbSettings.Password,
                        dbSettings.Email,
                        dbSettings.SenderName
                    );
                }

                _logger.LogWarning(" No settings in database, using appsettings.json");
                
                var smtpHost = _configuration["EmailSettings:SmtpHost"];
                var smtpPortStr = _configuration["EmailSettings:SmtpPort"];
                var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
                var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                var fromEmail = _configuration["EmailSettings:FromEmail"];
                var fromName = _configuration["EmailSettings:FromName"];

                _logger.LogInformation($"   Email Configuration from appsettings.json:");
                _logger.LogInformation($"   SmtpHost: {smtpHost ?? "NULL"}");
                _logger.LogInformation($"   SmtpPort: {smtpPortStr ?? "NULL"}");
                _logger.LogInformation($"   SmtpUsername: {smtpUsername ?? "NULL"}");
                _logger.LogInformation($"   FromEmail: {fromEmail ?? "NULL"}");

                if (string.IsNullOrEmpty(smtpHost))
                    throw new InvalidOperationException("SmtpHost is not configured");
                if (string.IsNullOrEmpty(smtpUsername))
                    throw new InvalidOperationException("SmtpUsername is not configured");
                if (string.IsNullOrEmpty(smtpPassword))
                    throw new InvalidOperationException("SmtpPassword is not configured");

                var smtpPort = int.Parse(smtpPortStr ?? "587");

                return (
                    smtpHost,
                    smtpPort,
                    smtpUsername,
                    smtpPassword,
                    fromEmail ?? smtpUsername,
                    fromName ?? "Mail Pazarlama"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error getting mail settings: {ex.Message}");
                throw;
            }
        }

        public async Task SendVerificationEmailAsync(string toEmail, string userName, int userId)
        {
            try
            {
                var verificationLink = $"http://localhost:5151/auth/verify-email?token={userId}";
                
                var subject = " E-posta Adresinizi Doğrulayın";
                var body = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                    </head>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                            <h2 style='color: #4CAF50;'>Merhaba {userName}!</h2>
                            <p>Mail Pazarlama Uygulaması'na hoş geldiniz.</p>
                            <p>Hesabınızı aktif etmek için aşağıdaki butona tıklayın:</p>
                            <a href='{verificationLink}' 
                               style='display: inline-block; padding: 12px 24px; margin: 20px 0; 
                                      background-color: #4CAF50; color: white; text-decoration: none; 
                                      border-radius: 5px; font-weight: bold;'>
                                E-postamı Doğrula
                            </a>
                            <p style='color: #666; font-size: 12px;'>
                                Eğer bu işlemi siz yapmadıysanız, bu e-postayı görmezden gelebilirsiniz.
                            </p>
                        </div>
                    </body>
                    </html>
                ";

                await SendEmailAsync(toEmail, subject, body);
                
                _logger.LogInformation($" Verification email sent to: {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Failed to send verification email: {ex.Message}");
                throw;
            }
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, int userId)
        {
            try
            {
                var resetLink = $"http://localhost:5151/auth/reset-password?token={userId}";
                
                var subject = " Şifre Sıfırlama Talebi";
                var body = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                    </head>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                            <h2 style='color: #FF5722;'>Merhaba {userName}!</h2>
                            <p>Şifre sıfırlama talebiniz alındı.</p>
                            <p>Yeni bir şifre oluşturmak için aşağıdaki butona tıklayın:</p>
                            <a href='{resetLink}' 
                               style='display: inline-block; padding: 12px 24px; margin: 20px 0; 
                                      background-color: #FF5722; color: white; text-decoration: none; 
                                      border-radius: 5px; font-weight: bold;'>
                                Şifremi Sıfırla
                            </a>
                            <p style='color: #666; font-size: 12px;'>
                                Eğer bu işlemi siz yapmadıysanız, hesabınızın güvenliği için şifrenizi değiştirmenizi öneririz.
                            </p>
                        </div>
                    </body>
                    </html>
                ";

                await SendEmailAsync(toEmail, subject, body);
                
                _logger.LogInformation($" Password reset email sent to: {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Failed to send password reset email: {ex.Message}");
                throw;
            }
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var (smtpHost, smtpPort, username, password, fromEmail, fromName) = await GetMailSettingsAsync();

                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Timeout = 30000
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                    Priority = MailPriority.Normal
                };

                mailMessage.To.Add(toEmail);

                _logger.LogInformation($" Sending email to: {toEmail}");
                
                await smtpClient.SendMailAsync(mailMessage);
                
                _logger.LogInformation($" Email sent successfully to: {toEmail}");
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError($"   SMTP Error: {smtpEx.Message}");
                _logger.LogError($"   StatusCode: {smtpEx.StatusCode}");
                throw new Exception($"SMTP Error: {smtpEx.Message}", smtpEx);
            }
            catch (Exception ex)
            {
                _logger.LogError($" General error: {ex.Message}");
                _logger.LogError($"   StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        /// Toplu mail gönderimi (liste)
        public async Task<(int success, int failed)> SendBulkEmailAsync(
            List<string> recipients, 
            string subject, 
            string body)
        {
            int successCount = 0;
            int failedCount = 0;

            _logger.LogInformation($" Starting bulk email to {recipients.Count} recipients");

            foreach (var recipient in recipients)
            {
                try
                {
                    await SendEmailAsync(recipient, subject, body);
                    successCount++;
                    
                    await Task.Delay(2000);
                }
                catch (Exception ex)
                {
                    failedCount++;
                    _logger.LogError($" Failed to send email to {recipient}: {ex.Message}");
                }
            }

            _logger.LogInformation($" Bulk email completed: {successCount} success, {failedCount} failed");
            return (successCount, failedCount);
        }

        public async Task<bool> SendTemplateEmailAsync(
            string toEmail, 
            string subject, 
            string templateContent, 
            Dictionary<string, string>? placeholders = null)
        {
            try
            {
                string body = templateContent;
                
                if (placeholders != null)
                {
                    foreach (var placeholder in placeholders)
                    {
                        body = body.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
                    }
                }

                await SendEmailAsync(toEmail, subject, body);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error sending template email: {ex.Message}");
                return false;
            }
        }

        public async Task<(bool success, string message)> TestConnectionAsync()
        {
            try
            {
                var (smtpHost, smtpPort, username, password, fromEmail, fromName) = await GetMailSettingsAsync();

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = true,
                    Timeout = 10000
                };

                var message = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = "Test Mail - Mail Pazarlama Uygulaması",
                    Body = "Bu bir test mailidir. SMTP bağlantınız başarılı!",
                    IsBodyHtml = false
                };
                message.To.Add(fromEmail);

                await client.SendMailAsync(message);
                
                return (true, " Test maili başarıyla gönderildi!");
            }
            catch (Exception ex)
            {
                return (false, $" Bağlantı hatası: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> TestConnectionWithSettingsAsync(MailSettings settings)
        {
            try
            {
                using var client = new SmtpClient(settings.SmtpServer, settings.Port)
                {
                    Credentials = new NetworkCredential(settings.Email, settings.Password),
                    EnableSsl = settings.UseSSL,
                    Timeout = 10000
                };

                var message = new MailMessage
                {
                    From = new MailAddress(settings.Email, settings.SenderName),
                    Subject = "Test Mail - Mail Pazarlama Uygulaması",
                    Body = "Bu bir test mailidir. SMTP ayarlarınız doğru!",
                    IsBodyHtml = false
                };
                message.To.Add(settings.Email);

                await client.SendMailAsync(message);
                
                return (true, " Test maili başarıyla gönderildi!");
            }
            catch (Exception ex)
            {
                return (false, $" Bağlantı hatası: {ex.Message}");
            }
        }
    }
}
