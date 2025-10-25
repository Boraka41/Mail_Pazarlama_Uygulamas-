using Microsoft.AspNetCore.Mvc;
using Mail_Pazarlama_Uygulaması.Services;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StatisticsService _statisticsService;

        public HomeController(
            ILogger<HomeController> logger,
            StatisticsService statisticsService)
        {
            _logger = logger;
            _statisticsService = statisticsService;
        }
        
        [HttpGet] 
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("🏠 ===== HomeController.Index ÇAĞRILDI =====");
            
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                var userName = HttpContext.Session.GetString("UserName");
                var userEmail = HttpContext.Session.GetString("UserEmail");

                _logger.LogInformation($"   Home/Index Session Check:");
                _logger.LogInformation($"   SessionId: {HttpContext.Session.Id}");
                _logger.LogInformation($"   UserId: {userId}");
                _logger.LogInformation($"   UserName: {userName}");
                _logger.LogInformation($"   UserEmail: {userEmail}");

                if (!userId.HasValue)
                {
                    _logger.LogWarning("Session bulunamadı, login'e yönlendiriliyor");
                    TempData["ErrorMessage"] = "Oturumunuz sonlanmış. Lütfen tekrar giriş yapın.";
                    return RedirectToAction("Login", "Auth");
                }

                ViewBag.UserName = userName ?? "Kullanıcı";
                ViewBag.UserEmail = userEmail ?? "";
                ViewBag.UserId = userId.Value;
                ViewBag.IsLoggedIn = true;

                _logger.LogInformation($"Session valid, UserId={userId}");

                _logger.LogInformation("📊 İstatistikler hesaplanıyor...");
                var stats = await _statisticsService.GetDashboardStatisticsAsync(userId.Value);

                ViewBag.TotalSubscribers = stats.TotalSubscribers;
                ViewBag.TotalTemplates = stats.TotalTemplates;
                ViewBag.TotalSentEmails = stats.TotalSentEmails;
                ViewBag.SuccessfulEmails = stats.SuccessfulEmails;
                ViewBag.FailedEmails = stats.FailedEmails;
                ViewBag.PendingEmails = stats.PendingEmails;
                ViewBag.SuccessRate = stats.SuccessRate;

                _logger.LogInformation($"   İstatistikler ViewBag'e aktarıldı:");
                _logger.LogInformation($"   Aboneler: {stats.TotalSubscribers}");
                _logger.LogInformation($"   Şablonlar: {stats.TotalTemplates}");
                _logger.LogInformation($"   Gönderilen: {stats.TotalSentEmails}");

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError($"   HomeController.Index Error: {ex.Message}");
                _logger.LogError($"   StackTrace: {ex.StackTrace}");
                
                TempData["ErrorMessage"] = "İstatistikler yüklenirken hata oluştu.";
                
                // Hata durumunda sıfır göster
                ViewBag.TotalSubscribers = 0;
                ViewBag.TotalTemplates = 0;
                ViewBag.TotalSentEmails = 0;
                ViewBag.SuccessfulEmails = 0;
                ViewBag.FailedEmails = 0;
                ViewBag.PendingEmails = 0;
                ViewBag.SuccessRate = 0;
                
                return View();
            }
        }
        
        [HttpGet]
        public IActionResult Error()
        {
            return View();
        }
    }
}
