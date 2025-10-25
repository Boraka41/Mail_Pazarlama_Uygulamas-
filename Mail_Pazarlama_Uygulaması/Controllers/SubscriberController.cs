using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;
using Mail_Pazarlama_Uygulaması.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    public class SubscriberController : Controller
    {
        private readonly SubscriberService _subscriberService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<SubscriberController> _logger;

        public SubscriberController(
            SubscriberService subscriberService,
            IUserRepository userRepository,
            ILogger<SubscriberController> logger)
        {
            _subscriberService = subscriberService;
            _userRepository = userRepository;
            _logger = logger;
        }

        // Session kontrolü
        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Subscriber/Index
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            DateTime? startDate,
            DateTime? endDate)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("️ Yetkisiz abone listesi erişimi");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var user = await _userRepository.GetByIdAsync(userId.Value);
                ViewBag.UserName = user != null
                    ? $"{user.FirstName} {user.LastName}"
                    : "Kullanıcı";

                var subscribers = await _subscriberService.SearchSubscribersAsync(
                    userId.Value,
                    searchTerm,
                    startDate,
                    endDate);

                var stats = await _subscriberService.GetSubscriberStatsAsync(userId.Value);

                ViewBag.TotalSubscribers = stats.TotalSubscribers;
                ViewBag.SentEmailCount = stats.SentEmailCount;
                ViewBag.NotSentEmailCount = stats.NotSentEmailCount;

                ViewBag.SearchTerm = searchTerm;
                ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

                _logger.LogInformation(" Abone listesi görüntülendi - UserId: {UserId}, Toplam: {Count}",
                    userId.Value, subscribers.Count);

                return View(subscribers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Abone listesi yüklenirken hata - UserId: {UserId}", userId.Value);
                TempData["ErrorMessage"] = "Aboneler yüklenirken bir hata oluştu!";
                return View(new List<Subscribers>());
            }
        }

        // POST: /Subscriber/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(string email)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var subscriber = await _subscriberService.AddSubscriberAsync(userId.Value, email);

                TempData["SuccessMessage"] = $" {email} başarıyla abone listesine eklendi!";
                _logger.LogInformation(" Abone eklendi: {Email} - UserId: {UserId}", email, userId.Value);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                _logger.LogWarning("️ Abone ekleme hatası: {Message}", ex.Message);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Abone eklenirken bir hata oluştu!";
                _logger.LogError(ex, " Abone ekleme hatası - Email: {Email}", email);
            }

            return RedirectToAction("Index");
        }

        // POST: /Subscriber/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await _subscriberService.DeleteSubscriberAsync(id, userId.Value);

                TempData["SuccessMessage"] = " Abone başarıyla silindi!";
                _logger.LogInformation(" Abone silindi - Id: {Id}, UserId: {UserId}", id, userId.Value);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                _logger.LogWarning("️ Yetkisiz silme denemesi - Id: {Id}, UserId: {UserId}", id, userId.Value);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Abone silinirken bir hata oluştu!";
                _logger.LogError(ex, " Abone silme hatası - Id: {Id}", id);
            }

            return RedirectToAction("Index");
        }
    }
}
