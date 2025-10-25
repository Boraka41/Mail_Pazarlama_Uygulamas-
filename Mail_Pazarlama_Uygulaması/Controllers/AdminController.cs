using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using System.Security.Cryptography;
using System.Text;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(AppDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }
        
        // Admin Login Sayfası
        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("🔓 Admin Login sayfası açıldı");

            if (HttpContext.Session.GetInt32("AdminId") != null)
            {
                _logger.LogInformation(" Admin zaten giriş yapmış, Dashboard'a yönlendiriliyor");
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        // Admin Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            _logger.LogInformation(" Admin giriş denemesi: {Email}", email);

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                _logger.LogWarning("️ Boş email veya şifre ile giriş denemesi");
                ViewBag.Error = "Email ve şifre alanları zorunludur.";
                return View();
            }

            try
            {
                var passwordHash = HashPassword(password);
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Email == email && a.PasswordHash == passwordHash);

                if (admin == null)
                {
                    _logger.LogWarning(" Başarısız giriş denemesi: {Email}", email);
                    ViewBag.Error = "Email veya şifre hatalı!";
                    return View();
                }

                if (!admin.IsActive)
                {
                    _logger.LogWarning(" Pasif admin giriş denemesi: {Email}", email);
                    ViewBag.Error = "Hesabınız pasif durumda!";
                    return View();
                }

                // Session'a admin bilgilerini kaydet
                HttpContext.Session.SetInt32("AdminId", admin.Id);
                HttpContext.Session.SetString("AdminName", admin.FullName);
                HttpContext.Session.SetString("AdminEmail", admin.Email);
                HttpContext.Session.SetString("AdminRole", admin.Role);

                _logger.LogInformation(" Admin başarıyla giriş yaptı: {Email}", email);

                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Admin login hatası: {Email}", email);
                ViewBag.Error = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return View();
            }
        }

        // Admin Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdminLoggedIn())
            {
                _logger.LogWarning("⚠️ Yetkisiz Dashboard erişim denemesi");
                return RedirectToAction("Login");
            }

            try
            {
                var adminId = HttpContext.Session.GetInt32("AdminId");
                _logger.LogInformation("📊 Dashboard açıldı - AdminId: {AdminId}", adminId);

                // Kullanıcı istatistikleri
                var totalUsers = await _context.Users.CountAsync();
                var activeUsers = await _context.Users.CountAsync(u => u.IsActive);
                var passiveUsers = totalUsers - activeUsers;
                var todayRegistrations = await _context.Users
                    .CountAsync(u => u.CreatedAt.Date == DateTime.Today);

                // Kullanıcı listesi
                var users = await _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .ToListAsync();

                // ViewModel oluştur
                var model = new AdminDashboardViewModel
                {
                    TotalUsers = totalUsers,
                    ActiveUsers = activeUsers,
                    PassiveUsers = passiveUsers,
                    TodayRegistrations = todayRegistrations,
                    Users = users
                };

                ViewBag.AdminName = HttpContext.Session.GetString("AdminName");
                ViewBag.AdminRole = HttpContext.Session.GetString("AdminRole");

                _logger.LogInformation(" Dashboard yüklendi - Toplam: {Total}, Aktif: {Active}, Pasif: {Passive}, Bugün: {Today}", 
                    totalUsers, activeUsers, passiveUsers, todayRegistrations);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Dashboard yükleme hatası");
                ViewBag.Error = "Dashboard yüklenirken bir hata oluştu.";
                return View(new AdminDashboardViewModel());
            }
        }

        // Kullanıcıyı Pasife Alma
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            if (!IsAdminLoggedIn())
            {
                _logger.LogWarning("️ Yetkisiz durum değiştirme denemesi");
                return Json(new { success = false, message = "Oturum süreniz dolmuş." });
            }

            try
            {
                _logger.LogInformation(" Kullanıcı durum değiştirme isteği: UserId={UserId}", id);

                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    _logger.LogWarning(" Kullanıcı bulunamadı: UserId={UserId}", id);
                    return Json(new { success = false, message = "Kullanıcı bulunamadı!" });
                }

                // Durumu değiştir
                user.IsActive = !user.IsActive;
                user.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                var statusText = user.IsActive ? "aktif" : "pasif";
                _logger.LogInformation(" Kullanıcı durumu değiştirildi: UserId={UserId}, Email={Email}, Durum={Status}", 
                    id, user.Email, statusText);

                return Json(new
                {
                    success = true,
                    message = $"Kullanıcı başarıyla {statusText} edildi!",
                    isActive = user.IsActive
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Kullanıcı durum değiştirme hatası: UserId={UserId}", id);
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        // Kullanıcı Silme
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdminLoggedIn())
            {
                _logger.LogWarning("️ Yetkisiz silme denemesi");
                return Json(new { success = false, message = "Oturum süreniz dolmuş." });
            }

            try
            {
                _logger.LogInformation("🗑 Kullanıcı silme isteği: UserId={UserId}", id);

                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    _logger.LogWarning(" Kullanıcı bulunamadı: UserId={UserId}", id);
                    return Json(new { success = false, message = "Kullanıcı bulunamadı!" });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation(" Kullanıcı silindi: UserId={UserId}, Email={Email}", id, user.Email);

                return Json(new { success = true, message = "Kullanıcı başarıyla silindi!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Kullanıcı silme hatası: UserId={UserId}", id);
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        // Kullanıcı Detay
        [HttpGet]
        public async Task<IActionResult> UserDetail(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Login");
            }

            try
            {
                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    _logger.LogWarning(" Kullanıcı bulunamadı: UserId={UserId}", id);
                    return NotFound();
                }

                ViewBag.AdminName = HttpContext.Session.GetString("AdminName");
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Kullanıcı detay hatası: UserId={UserId}", id);
                return RedirectToAction("Dashboard");
            }
        }

        // Admin Çıkış
        [HttpGet]
        public IActionResult Logout()
        {
            var adminEmail = HttpContext.Session.GetString("AdminEmail");
            HttpContext.Session.Clear();
            
            _logger.LogInformation(" Admin çıkış yaptı: {Email}", adminEmail);
            
            return RedirectToAction("Login");
        }

        // ===== YARDIMCI METODLAR =====
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetInt32("AdminId") != null;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
