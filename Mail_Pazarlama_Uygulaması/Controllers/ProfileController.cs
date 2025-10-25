using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    [Route("profile")]
    public class ProfileController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(UserService userService, ILogger<ProfileController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // Profil sayfasını göster
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                _logger.LogWarning(" Unauthorized profile access attempt");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var user = await _userService.GetUserByIdAsync(userId.Value);

                if (user == null)
                {
                    _logger.LogWarning($" User not found: {userId}");
                    return RedirectToAction("Login", "Auth");
                }

                var model = new ProfileViewModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    CurrentEmail = user.Email
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($" Profile page error: {ex.Message}");
                TempData["ErrorMessage"] = "Profil bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Index", "Home");
            }
        }

        // Profil güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] ProfileViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                _logger.LogWarning("️ Unauthorized profile update attempt");
                return RedirectToAction("Login", "Auth");
            }

            // Model validasyonu
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("️ Profile update validation failed");
                return View("Index", model);
            }

            try
            {
                var user = await _userService.GetUserByIdAsync(userId.Value);

                if (user == null)
                {
                    _logger.LogWarning($"️ User not found: {userId}");
                    return RedirectToAction("Login", "Auth");
                }

                _logger.LogInformation($" Profile update attempt for user: {user.Email}");

                // E-posta değişikliği kontrolü
                bool emailChanged = !string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase);

                if (emailChanged)
                {
                    _logger.LogInformation($" Email change detected: {user.Email} -> {model.Email}");

                    // Yeni e-posta başka bir kullanıcıya ait mi?
                    var existingUser = await _userService.GetUserByEmailAsync(model.Email);
                    
                    if (existingUser != null && existingUser.Id != userId.Value)
                    {
                        _logger.LogWarning($"️ Email already in use: {model.Email}");
                        ModelState.AddModelError("Email", "Bu e-posta adresi başka bir kullanıcı tarafından kullanılmaktadır.");
                        return View("Index", model);
                    }
                }

                // Şifre değişikliği kontrolü
                if (!string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    _logger.LogInformation(" Password change requested");

                    // Mevcut şifre kontrolü
                    if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                    {
                        _logger.LogWarning("️ Current password not provided");
                        ModelState.AddModelError("CurrentPassword", "Şifre değiştirmek için mevcut şifrenizi girmelisiniz.");
                        return View("Index", model);
                    }

                    // Mevcut şifre doğrulama
                    if (!_userService.VerifyPassword(user, model.CurrentPassword))
                    {
                        _logger.LogWarning("️ Current password incorrect");
                        ModelState.AddModelError("CurrentPassword", "Mevcut şifreniz hatalı.");
                        return View("Index", model);
                    }

                    _logger.LogInformation(" Current password verified");
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.UpdatedAt = DateTime.Now;

                var updatedUser = await _userService.UpdateUserAsync(user, model.NewPassword);

                _logger.LogInformation($" Profile updated successfully: {updatedUser.Email}");

                if (emailChanged)
                {
                    HttpContext.Session.SetString("UserEmail", updatedUser.Email);
                    _logger.LogInformation(" Session email updated");
                }

                HttpContext.Session.SetString("UserName", $"{updatedUser.FirstName} {updatedUser.LastName}");

                TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
                
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"️ Profile update validation error: {ex.Message}");
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError($" Profile update error: {ex.Message}\n{ex.StackTrace}");
                ModelState.AddModelError(string.Empty, "Profil güncellenirken bir hata oluştu. Lütfen tekrar deneyin.");
                return View("Index", model);
            }
        }
    }
}
