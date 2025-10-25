// Controllers/MailSettingsController.cs
using Microsoft.AspNetCore.Mvc;
using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;
using Mail_Pazarlama_Uygulaması.Services;
using System.Net.Mail;
using System.Net;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    public class MailSettingsController : Controller
    {
        private readonly IMailSettingsRepository _mailSettingsRepository;
        private readonly MailSettingsService _mailSettingsService;
        private readonly ILogger<MailSettingsController> _logger;

        public MailSettingsController(
            IMailSettingsRepository mailSettingsRepository,
            MailSettingsService mailSettingsService,
            ILogger<MailSettingsController> logger)
        {
            _mailSettingsRepository = mailSettingsRepository;
            _mailSettingsService = mailSettingsService;
            _logger = logger;
        }

        // GET: MailSettings
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("📧 Mail ayarları sayfası açıldı");
                var settings = await _mailSettingsRepository.GetActiveSettingsAsync();
                return View(settings ?? new MailSettings());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Mail ayarları yüklenirken hata");
                TempData["ErrorMessage"] = "Mail ayarları yüklenirken bir hata oluştu!";
                return View(new MailSettings());
            }
        }

        // POST: MailSettings/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(MailSettings model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.SmtpServer))
                {
                    TempData["ErrorMessage"] = "Mail sunucusu adresi zorunludur!";
                    return View("Index", model);
                }

                if (model.Port <= 0 || model.Port > 65535)
                {
                    TempData["ErrorMessage"] = "SMTP port numarası 1-65535 arasında olmalıdır!";
                    return View("Index", model);
                }

                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    TempData["ErrorMessage"] = "Mail adresi zorunludur!";
                    return View("Index", model);
                }

                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    TempData["ErrorMessage"] = "Parola zorunludur!";
                    return View("Index", model);
                }

                if (!_mailSettingsService.IsValidEmail(model.Email))
                {
                    TempData["ErrorMessage"] = "Geçerli bir mail adresi giriniz!";
                    return View("Index", model);
                }

                var result = await _mailSettingsRepository.CreateOrUpdateAsync(model);

                if (result)
                {
                    _logger.LogInformation(" Mail ayarları kaydedildi - Email: {Email}", model.Email);
                    TempData["SuccessMessage"] = "Mail ayarları başarıyla kaydedildi!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Mail ayarları kaydedilirken bir hata oluştu!";
                    return View("Index", model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Mail ayarları kaydetme hatası");
                TempData["ErrorMessage"] = "Mail ayarları kaydedilirken bir hata oluştu!";
                return View("Index", model);
            }
        }

        // POST: MailSettings/Test
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestConnection(MailSettings model)
        {
            try
            {
                _logger.LogInformation("🔌 SMTP bağlantı testi başlatıldı");

                if (string.IsNullOrWhiteSpace(model.SmtpServer))
                {
                    TempData["ErrorMessage"] = "SMTP sunucu adresi boş olamaz!";
                    return View("Index", model);
                }

                if (model.Port <= 0 || model.Port > 65535)
                {
                    TempData["ErrorMessage"] = "SMTP port numarası 1-65535 arasında olmalıdır!";
                    return View("Index", model);
                }

                if (!_mailSettingsService.IsValidEmail(model.Email))
                {
                    TempData["ErrorMessage"] = "Geçersiz email adresi!";
                    return View("Index", model);
                }

                using var client = new SmtpClient(model.SmtpServer, model.Port)
                {
                    Credentials = new NetworkCredential(model.Email, model.Password),
                    EnableSsl = model.UseSSL,
                    Timeout = 10000
                };

                var message = new MailMessage
                {
                    From = new MailAddress(model.Email, model.SenderName),
                    Subject = "Test Mail - Mail Pazarlama Uygulaması",
                    Body = $@"
                        <h2> SMTP Bağlantı Testi Başarılı!</h2>
                        <p>Bu bir test mailidir.</p>
                        <hr>
                        <p><strong>SMTP Sunucu:</strong> {model.SmtpServer}</p>
                        <p><strong>Port:</strong> {model.Port}</p>
                        <p><strong>SSL:</strong> {(model.UseSSL ? "Aktif" : "Pasif")}</p>
                        <p><strong>Test Zamanı:</strong> {DateTime.Now:dd.MM.yyyy HH:mm:ss}</p>
                    ",
                    IsBodyHtml = true
                };
                message.To.Add(model.Email);

                await client.SendMailAsync(message);

                _logger.LogInformation(" Test maili başarıyla gönderildi - Email: {Email}", model.Email);
                TempData["SuccessMessage"] = " Test maili başarıyla gönderildi! SMTP ayarları çalışıyor.";
                return RedirectToAction(nameof(Index));
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, " SMTP hatası: {Message}", ex.Message);
                TempData["ErrorMessage"] = $" SMTP Hatası: {ex.Message}";
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " SMTP test hatası");
                TempData["ErrorMessage"] = $" Bağlantı testi başarısız: {ex.Message}";
                return View("Index", model);
            }
        }
    }
}
